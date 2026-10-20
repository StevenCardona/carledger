import type { JSX, ReactNode } from "react";
import { HelpCircle, Lock } from "lucide-react";

interface IAuthFormPanelViewProps {
  children: ReactNode;
}

/**
 * Right-side auth chrome around Clerk SignIn / SignUp.
 * Title and mode switching come from Clerk (Appearance + localization).
 */
export function AuthFormPanelView({
  children,
}: IAuthFormPanelViewProps): JSX.Element {
  return (
    <div className="flex h-full min-h-dvh flex-col justify-center px-6 py-8 sm:px-10 lg:min-h-0 lg:px-16 lg:py-6">
      <div className="mx-auto flex w-full max-w-md flex-col items-center space-y-6 text-center">
        <div className="w-full">{children}</div>

        <div className="flex w-full items-center justify-between gap-3 border-t border-border pt-5 text-xs text-muted-foreground">
          <p className="inline-flex items-center gap-1.5">
            <Lock className="size-3.5 text-success" aria-hidden />
            Conexión cifrada TLS 256-bit
          </p>
          <a
            href="mailto:soporte@carledger.app"
            className="inline-flex items-center gap-1.5 hover:text-foreground"
          >
            <HelpCircle className="size-3.5" aria-hidden />
            Ayuda y soporte
          </a>
        </div>
      </div>
    </div>
  );
}
