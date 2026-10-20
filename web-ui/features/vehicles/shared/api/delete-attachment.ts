import { apiAgent } from "@/lib/api/api-agent";

/**
 * Soft-deletes an attachment owned by the authenticated user.
 */
export function deleteAttachment(attachmentId: string): Promise<void> {
  return apiAgent.delete<void>(`/api/v1/attachments/${attachmentId}`);
}
