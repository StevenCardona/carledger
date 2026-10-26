"use client";

import type { JSX, ReactNode } from "react";
import Link from "next/link";
import { UserButton } from "@clerk/nextjs";
import { Car } from "lucide-react";

import { cn } from "@/lib/utils";
import {
  MOBILE_NAV_ITEMS,
  SIDEBAR_NAV_ITEMS,
} from "@/shared/layout/navigation";
import { SidebarAccount } from "@/shared/layout/sidebar-account";
import { SidebarAggregateConsent } from "@/shared/layout/sidebar-aggregate-consent";

interface IAppShellViewProps {
  children: ReactNode;
  activePath: string;
}

function isNavItemActive(href: string, activePath: string): boolean {
  if (href === "/") {
    return activePath === "/";
  }
  return activePath === href || activePath.startsWith(`${href}/`);
}

/**
 * Authenticated chrome: dark sidebar (desktop) and bottom bar (mobile).
 */
export function AppShellView({
  children,
  activePath,
}: IAppShellViewProps): JSX.Element {
  return (
    <div className="flex h-dvh overflow-hidden bg-surface-page">
      <aside className="hidden h-full w-64 shrink-0 flex-col bg-sidebar text-sidebar-foreground md:flex">
        <div className="flex items-center gap-3 px-5 py-6">
          <div className="flex size-9 items-center justify-center rounded-lg bg-sidebar-primary text-sidebar-primary-foreground">
            <Car className="size-5" aria-hidden />
          </div>
          <div>
            <p className="font-bold">CarLedger</p>
            <p className="text-xs text-sidebar-foreground/70">
              Tu vehículo, en buenas manos
            </p>
          </div>
        </div>

        <nav className="flex flex-1 flex-col gap-1 px-3" aria-label="Principal">
          {SIDEBAR_NAV_ITEMS.map((item) => {
            const Icon = item.icon;
            const isActive = item.enabled && isNavItemActive(item.href, activePath);
            const className = cn(
              "flex items-center gap-3 rounded-lg px-3 py-2.5 text-sm font-medium transition-colors",
              isActive
                ? "bg-sidebar-primary text-sidebar-primary-foreground"
                : "text-sidebar-foreground/80 hover:bg-sidebar-accent hover:text-sidebar-accent-foreground",
              !item.enabled && "pointer-events-none opacity-50",
            );

            if (!item.enabled) {
              return (
                <span key={item.label} className={className}>
                  <Icon className="size-4" aria-hidden />
                  {item.label}
                </span>
              );
            }

            return (
              <Link key={item.label} href={item.href} className={className}>
                <Icon className="size-4" aria-hidden />
                {item.label}
              </Link>
            );
          })}
        </nav>

        <div className="border-t border-sidebar-border px-3 py-4">
          <SidebarAggregateConsent />
          <SidebarAccount />
        </div>
      </aside>

      <div className="flex min-h-0 min-w-0 flex-1 flex-col overflow-y-auto pb-20 md:pb-0">
        <main className="flex-1 px-4 py-6 md:px-6 lg:px-8">{children}</main>
      </div>

      <nav
        className="fixed inset-x-0 bottom-0 z-40 border-t border-border bg-white md:hidden"
        aria-label="Móvil"
      >
        <ul className="grid grid-cols-3">
          {MOBILE_NAV_ITEMS.map((item) => {
            const Icon = item.icon;
            const isActive =
              item.enabled && isNavItemActive(item.href, activePath);
            return (
              <li key={item.label}>
                {item.enabled ? (
                  <Link
                    href={item.href}
                    className={cn(
                      "flex flex-col items-center gap-1 px-2 py-3 text-xs font-medium",
                      isActive ? "text-primary" : "text-muted-foreground",
                    )}
                  >
                    <Icon className="size-5" aria-hidden />
                    {item.label}
                  </Link>
                ) : (
                  <span className="flex flex-col items-center gap-1 px-2 py-3 text-xs font-medium text-muted-foreground/50">
                    <Icon className="size-5" aria-hidden />
                    {item.label}
                  </span>
                )}
              </li>
            );
          })}
          <li className="flex flex-col items-center justify-center gap-1 px-2 py-2 text-xs font-medium text-muted-foreground">
            <UserButton
              appearance={{
                elements: {
                  avatarBox: "size-7",
                },
              }}
            />
            <span>Cuenta</span>
          </li>
        </ul>
      </nav>
    </div>
  );
}
