"use client";

import { useRef, type JSX } from "react";
import { UserButton, useUser } from "@clerk/nextjs";

/**
 * Sidebar account row: avatar + name + email.
 * The full-width button opens the Clerk UserButton menu via a hidden trigger.
 */
export function SidebarAccount(): JSX.Element {
  const { user, isLoaded } = useUser();
  const userButtonHostRef = useRef<HTMLDivElement>(null);

  const emailLocal =
    user?.primaryEmailAddress?.emailAddress?.split("@")[0]?.trim() || "";
  const displayName =
    user?.fullName?.trim() ||
    user?.firstName?.trim() ||
    emailLocal ||
    "Cuenta";
  const email = user?.primaryEmailAddress?.emailAddress ?? "";
  const imageUrl = user?.imageUrl;

  function openAccountMenu(): void {
    const trigger = userButtonHostRef.current?.querySelector("button");
    trigger?.click();
  }

  return (
    <div className="relative">
      <button
        type="button"
        onClick={openAccountMenu}
        className="flex w-full min-h-12 cursor-pointer items-center gap-3 rounded-lg px-3 py-2 text-left transition-colors hover:bg-sidebar-accent"
      >
        {imageUrl ? (
          // eslint-disable-next-line @next/next/no-img-element -- Clerk user avatar URL
          <img
            src={imageUrl}
            alt=""
            className="size-8 shrink-0 rounded-full object-cover"
          />
        ) : (
          <span className="flex size-8 shrink-0 items-center justify-center rounded-full bg-sidebar-primary text-xs font-semibold text-sidebar-primary-foreground">
            {displayName.charAt(0).toUpperCase()}
          </span>
        )}
        <div className="min-w-0 flex-1">
          {isLoaded ? (
            <>
              <p className="truncate text-sm font-medium text-sidebar-foreground">
                {displayName}
              </p>
              {email ? (
                <p className="truncate text-xs text-sidebar-foreground/60">
                  {email}
                </p>
              ) : null}
            </>
          ) : (
            <>
              <p className="h-4 w-24 animate-pulse rounded bg-sidebar-accent" />
              <p className="mt-1 h-3 w-32 animate-pulse rounded bg-sidebar-accent" />
            </>
          )}
        </div>
      </button>

      <div
        ref={userButtonHostRef}
        className="pointer-events-none absolute h-0 w-0 overflow-hidden opacity-0"
        aria-hidden
      >
        <UserButton
          appearance={{
            elements: {
              userButtonPopoverCard: "shadow-md",
            },
          }}
        />
      </div>
    </div>
  );
}
