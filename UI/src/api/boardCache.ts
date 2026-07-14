const VISIBLE_PROJECTS_KEY = 'tillwhen.board.visibleProjectIds'

export function loadVisibleProjectIds(): string[] | null {
  try {
    const raw = localStorage.getItem(VISIBLE_PROJECTS_KEY)
    return raw ? (JSON.parse(raw) as string[]) : null
  } catch {
    return null
  }
}

export function saveVisibleProjectIds(projectIds: string[]): void {
  try {
    localStorage.setItem(VISIBLE_PROJECTS_KEY, JSON.stringify(projectIds))
  } catch {
    // localStorage may be unavailable (e.g. private browsing) - visibility just
    // won't persist across reloads, which is not fatal.
  }
}
