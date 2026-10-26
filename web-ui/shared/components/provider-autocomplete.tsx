"use client";

import {
  useEffect,
  useId,
  useMemo,
  useRef,
  useState,
  type JSX,
  type KeyboardEvent,
} from "react";
import { useQuery } from "@tanstack/react-query";

import { listProviders } from "@/features/providers/api/list-providers";
import type { ProviderType } from "@/features/providers/types/provider";
import { normalizeSearchText } from "@/shared/components/searchable-select";
import { cn } from "@/lib/utils";

export interface IProviderAutocompleteProps {
  id?: string;
  type: ProviderType | string;
  value: string;
  onChange: (name: string, providerId: string | null) => void;
  onBlur?: () => void;
  cityId?: string | null;
  placeholder?: string;
  disabled?: boolean;
  invalid?: boolean;
  className?: string;
}

/**
 * Autocomplete for providers: suggests GET /providers and allows free text.
 */
export function ProviderAutocomplete({
  id,
  type,
  value,
  onChange,
  onBlur,
  cityId,
  placeholder = "Buscar o escribir…",
  disabled = false,
  invalid = false,
  className,
}: IProviderAutocompleteProps): JSX.Element {
  const listboxId = useId();
  const containerRef = useRef<HTMLDivElement>(null);
  const [open, setOpen] = useState(false);
  const [query, setQuery] = useState(value);
  const [highlightIndex, setHighlightIndex] = useState(0);
  const debounceRef = useRef<ReturnType<typeof setTimeout> | null>(null);
  const [debouncedQ, setDebouncedQ] = useState(value);

  useEffect(() => {
    setQuery(value);
  }, [value]);

  useEffect(() => {
    if (debounceRef.current) {
      clearTimeout(debounceRef.current);
    }
    debounceRef.current = setTimeout(() => {
      setDebouncedQ(query.trim());
    }, 250);
    return () => {
      if (debounceRef.current) {
        clearTimeout(debounceRef.current);
      }
    };
  }, [query]);

  const suggestionsQuery = useQuery({
    queryKey: ["providers", type, cityId, debouncedQ],
    queryFn: () =>
      listProviders({
        type,
        q: debouncedQ || undefined,
        cityId,
      }),
    enabled: open && !disabled,
    staleTime: 30_000,
  });

  const options = useMemo(() => {
    const items = suggestionsQuery.data ?? [];
    const needle = normalizeSearchText(query.trim());
    if (!needle) {
      return items;
    }
    return items.filter((item) =>
      normalizeSearchText(item.name).includes(needle),
    );
  }, [query, suggestionsQuery.data]);

  const createLabel =
    query.trim().length > 0 &&
    !options.some(
      (item) =>
        normalizeSearchText(item.name) === normalizeSearchText(query.trim()),
    )
      ? `Usar “${query.trim()}”`
      : null;

  useEffect(() => {
    function onDocMouseDown(event: MouseEvent): void {
      if (!containerRef.current?.contains(event.target as Node)) {
        setOpen(false);
      }
    }
    document.addEventListener("mousedown", onDocMouseDown);
    return () => document.removeEventListener("mousedown", onDocMouseDown);
  }, []);

  function selectName(name: string, providerId: string | null): void {
    onChange(name, providerId);
    setQuery(name);
    setOpen(false);
  }

  function onKeyDown(event: KeyboardEvent<HTMLInputElement>): void {
    const total = options.length + (createLabel ? 1 : 0);
    if (!open && (event.key === "ArrowDown" || event.key === "Enter")) {
      setOpen(true);
      return;
    }
    if (event.key === "Escape") {
      setOpen(false);
      return;
    }
    if (event.key === "ArrowDown") {
      event.preventDefault();
      setHighlightIndex((index) => (index + 1) % Math.max(total, 1));
      return;
    }
    if (event.key === "ArrowUp") {
      event.preventDefault();
      setHighlightIndex(
        (index) => (index - 1 + Math.max(total, 1)) % Math.max(total, 1),
      );
      return;
    }
    if (event.key === "Enter" && open) {
      event.preventDefault();
      if (highlightIndex < options.length) {
        const option = options[highlightIndex];
        if (option) {
          selectName(option.name, option.id);
        }
      } else if (createLabel) {
        selectName(query.trim(), null);
      }
    }
  }

  return (
    <div ref={containerRef} className={cn("relative", className)}>
      <input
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
        value={query}
        className={cn(
          "h-10 w-full rounded-lg border border-border bg-background px-3 text-sm text-foreground outline-none placeholder:text-muted-foreground focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 disabled:cursor-not-allowed disabled:opacity-50",
          invalid && "border-destructive",
        )}
        onChange={(event) => {
          const next = event.target.value;
          setQuery(next);
          onChange(next, null);
          setOpen(true);
          setHighlightIndex(0);
        }}
        onFocus={() => setOpen(true)}
        onBlur={onBlur}
        onKeyDown={onKeyDown}
      />
      {open ? (
        <ul
          id={listboxId}
          role="listbox"
          className="absolute z-40 mt-1 max-h-56 w-full overflow-auto rounded-lg border border-border bg-popover p-1 shadow-md"
        >
          {suggestionsQuery.isLoading ? (
            <li className="px-3 py-2 text-sm text-muted-foreground">
              Buscando…
            </li>
          ) : null}
          {options.map((option, index) => (
            <li key={option.id} role="option" aria-selected={highlightIndex === index}>
              <button
                type="button"
                className={cn(
                  "flex w-full rounded-md px-3 py-2 text-left text-sm",
                  highlightIndex === index
                    ? "bg-accent text-accent-foreground"
                    : "hover:bg-muted",
                )}
                onMouseDown={(event) => event.preventDefault()}
                onClick={() => selectName(option.name, option.id)}
              >
                {option.name}
              </button>
            </li>
          ))}
          {createLabel ? (
            <li role="option" aria-selected={highlightIndex === options.length}>
              <button
                type="button"
                className={cn(
                  "flex w-full rounded-md px-3 py-2 text-left text-sm",
                  highlightIndex === options.length
                    ? "bg-accent text-accent-foreground"
                    : "hover:bg-muted",
                )}
                onMouseDown={(event) => event.preventDefault()}
                onClick={() => selectName(query.trim(), null)}
              >
                {createLabel}
              </button>
            </li>
          ) : null}
          {!suggestionsQuery.isLoading &&
          options.length === 0 &&
          !createLabel ? (
            <li className="px-3 py-2 text-sm text-muted-foreground">
              Sin sugerencias
            </li>
          ) : null}
        </ul>
      ) : null}
    </div>
  );
}
