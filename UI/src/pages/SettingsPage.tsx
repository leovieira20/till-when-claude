import { useEffect, useState } from 'react'
import { getAllowanceSettings, updateAllowanceSettings } from '../api/client'

export function SettingsPage() {
  const [dailyAllowanceLimitHours, setDailyAllowanceLimitHours] = useState(8)
  const [error, setError] = useState<string | null>(null)
  const [success, setSuccess] = useState(false)
  const [submitting, setSubmitting] = useState(false)

  useEffect(() => {
    async function loadSettings() {
      try {
        const settings = await getAllowanceSettings()
        setDailyAllowanceLimitHours(settings.dailyAllowanceLimitHours)
      } catch {
        setError('Failed to load allowance settings.')
      }
    }

    void loadSettings()
  }, [])

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError(null)
    setSuccess(false)
    setSubmitting(true)

    try {
      const settings = await updateAllowanceSettings({ dailyAllowanceLimitHours })
      setDailyAllowanceLimitHours(settings.dailyAllowanceLimitHours)
      setSuccess(true)
    } catch {
      setError('Failed to update allowance settings.')
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <section>
      <h1>Settings</h1>
      <form onSubmit={handleSubmit}>
        <div className="field">
          <label htmlFor="dailyAllowanceLimitHours">Daily allowance limit (hours)</label>
          <input
            id="dailyAllowanceLimitHours"
            type="number"
            min={0}
            step={0.5}
            value={dailyAllowanceLimitHours}
            onChange={(event) => setDailyAllowanceLimitHours(Number(event.target.value))}
            required
          />
        </div>

        {error && <p className="error">{error}</p>}
        {success && <p>Settings saved.</p>}

        <button type="submit" disabled={submitting}>
          {submitting ? 'Saving…' : 'Save'}
        </button>
      </form>
    </section>
  )
}
