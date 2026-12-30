/** Short confirmations at the bottom of the page that something was saved. They hide by themselves. */
export function useNotify() {
  const toast = useToast();
  return {
    /** Shows what was done, e.g. "PRS-04 added". Each message gets its full time on screen. */
    saved: (message: string) => toast.add({ title: message, color: 'success', icon: 'i-lucide-circle-check' }),
  };
}
