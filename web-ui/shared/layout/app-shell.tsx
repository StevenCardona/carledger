"use client";

import type { JSX, ReactNode } from "react";
import { usePathname } from "next/navigation";

import { AppShellView } from "@/shared/layout/app-shell.view";

interface IAppShellProps {
  children: ReactNode;
}

/**
 * Authenticated app shell. Account / sign-out live in Clerk UserButton.
 */
export function AppShell({ children }: IAppShellProps): JSX.Element {
  const pathname = usePathname();

  return <AppShellView activePath={pathname}>{children}</AppShellView>;
}
