/**
 * Returns the URL only when safe for img/href use; otherwise null.
 * Allows http(s) and blob: (local object URL previews). Blocks javascript:, data:, etc.
 */
export function assertSafeMediaUrl(url: string | null | undefined): string | null {
  if (url == null || url.trim() === "") {
    return null;
  }

  try {
    const parsed = new URL(url, "https://carledger.local");
    if (
      parsed.protocol !== "http:"
      && parsed.protocol !== "https:"
      && parsed.protocol !== "blob:"
    ) {
      return null;
    }
    return url;
  } catch {
    return null;
  }
}
