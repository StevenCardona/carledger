"use client";

import {
  useCallback,
  useEffect,
  useId,
  useMemo,
  useRef,
  useState,
  type JSX,
  type KeyboardEvent,
} from "react";
import { ChevronDown } from "lucide-react";

import { cn } from "@/lib/utils";

export interface ISearchableSelectOption {
  id: string;
  label: string;
}

export interface ISearchableSelectProps {
  id?: string;
  options: readonly ISearchableSelectOption[];
  value: string;
  onChange: (value: string) => void;
  onBlur?: () => void;
  placeholder?: string;
  disabled?: boolean;
  invalid?: boolean;
  emptyMessage?: string;
  className?: string;
}

/**
 * Normalizes text for accent-insensitive contains matching (es).
 */
export function normalizeSearchText(value: string): string {
  return value
    .normalize("NFD")
    .replace(/\p{M}/gu, "")
    .toLocaleLowerCase("es");
}

/**
 * Type-to-filter select: input shell matches text fields; Arrow/Enter/Escape.
 */
export function SearchableSelect({
  id,
  options,
  value,
  onChange,
  onBlur,
  placeholder = "Buscar…",
  disabled = false,
  invalid = false,
  emptyMessage = "Sin resultados",
  className,
}: ISearchableSelectProps): JSX.Element {
  const listboxId = useId();
  const containerRef = useRef<HTMLDivElement>(null);
  const inputRef = useRef<HTMLInputElement>(null);
  const [open, setOpen] = useState(false);
  const [query, setQuery] = useState("");
  const [highlightIndex, setHighlightIndex] = useState(0);

  const selected = useMemo(
    () => options.find((option) => option.id === value) ?? null,
    [options, value],
  );

  const displayValue = open ? query : (selected?.label ?? "");

  const filtered = useMemo(() => {
    const needle = normalizeSearchText(query.trim());
    if (!needle) {
      return options;
    }
    return options.filter((option) =>
      normalizeSearchText(option.label).includes(needle),
    );
  }, [options, query]);

  useEffect(() => {
    setHighlightIndex(0);
  }, [query, open]);

  const closeList = useCallback(() => {
    setOpen(false);
    setQuery("");
    onBlur?.();
  }, [onBlur]);

  const selectOption = useCallback(
    (optionId: string) => {
      onChange(optionId);
      closeList();
      inputRef.current?.blur();
    },
    [onChange, closeList],
  );

  useEffect(() => {
    if (!open) {
      return;
    }

    function handlePointerDown(event: MouseEvent): void {
      if (
        containerRef.current &&
        !containerRef.current.contains(event.target as Node)
      ) {
        closeList();
      }
    }

    document.addEventListener("mousedown", handlePointerDown);
    return () => {
      document.removeEventListener("mousedown", handlePointerDown);
    };
  }, [open, closeList]);

  function handleFocus(): void {
    if (disabled) {
      return;
    }
    setOpen(true);
    setQuery(selected?.label ?? "");
  }

  function handleKeyDown(event: KeyboardEvent<HTMLInputElement>): void {
    if (disabled) {
      return;
    }

    if (event.key === "ArrowDown") {
      event.preventDefault();
      if (!open) {
        setOpen(true);
        setQuery(selected?.label ?? "");
        return;
      }
      setHighlightIndex((current) =>
        filtered.length === 0 ? 0 : Math.min(current + 1, filtered.length - 1),
      );
      return;
    }

    if (event.key === "ArrowUp") {
      event.preventDefault();
      if (!open) {
        return;
      }
      setHighlightIndex((current) => Math.max(current - 1, 0));
      return;
    }

    if (event.key === "Enter") {
      if (!open || filtered.length === 0) {
        return;
      }
      event.preventDefault();
      const option = filtered[highlightIndex];
      if (option) {
        selectOption(option.id);
      }
      return;
    }

    if (event.key === "Escape") {
      if (open) {
        event.preventDefault();
        closeList();
      }
    }
  }

  return (
    <div ref={containerRef} className={cn("relative", className)}>
      <div className="relative">
        <input
          ref={inputRef}
          id={id}
          type="text"
          role="combobox"
          aria-expanded={open}
          aria-controls={listboxId}
          aria-autocomplete="list"
          aria-invalid={invalid || undefined}
          autoComplete="off"
          disabled={disabled}
          placeholder={placeholder}
          value={displayValue}
          onChange={(event) => {
            if (!open) {
              setOpen(true);
            }
            setQuery(event.target.value);
            if (value) {
              onChange("");
            }
          }}
          onFocus={handleFocus}
          onKeyDown={handleKeyDown}
          onBlur={() => {
            // Blur after mousedown outside is handled via document listener;
            // keep RHF touched when closing via keyboard / tab.
            if (!open) {
              onBlur?.();
            }
          }}
          className={cn(
            "h-10 w-full rounded-lg border border-border bg-background py-2 pr-9 pl-3 text-sm text-foreground outline-none placeholder:text-muted-foreground focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 disabled:cursor-not-allowed disabled:opacity-60",
            invalid && "border-destructive",
          )}
        />
        <ChevronDown
          aria-hidden
          className="pointer-events-none absolute top-1/2 right-3 size-4 -translate-y-1/2 text-muted-foreground"
        />
      </div>

      {open && !disabled ? (
        <ul
          id={listboxId}
          role="listbox"
          className="absolute z-50 mt-1 max-h-56 w-full overflow-auto rounded-lg border border-border bg-card py-1 shadow-md"
        >
          {filtered.length === 0 ? (
            <li className="px-3 py-2 text-sm text-muted-foreground">
              {emptyMessage}
            </li>
          ) : (
            filtered.map((option, index) => {
              const isHighlighted = index === highlightIndex;
              const isSelected = option.id === value;
              return (
                <li
                  key={option.id}
                  role="option"
                  aria-selected={isSelected}
                  className={cn(
                    "cursor-pointer px-3 py-2 text-sm text-foreground",
                    isHighlighted && "bg-accent",
                    isSelected && !isHighlighted && "font-medium",
                  )}
                  onMouseEnter={() => {
                    setHighlightIndex(index);
                  }}
                  onMouseDown={(event) => {
                    event.preventDefault();
                    selectOption(option.id);
                  }}
                >
                  {option.label}
                </li>
              );
            })
          )}
        </ul>
      ) : null}
    </div>
  );
}
