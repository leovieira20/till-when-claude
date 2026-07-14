import { useEffect, useMemo, useState } from 'react'
import { archiveTask, createBoardTask, createProject, getBoardTasks, getProjects, linkTasks, unlinkTasks, updateTaskStatus } from '../api/client'
import { loadVisibleProjectIds, saveVisibleProjectIds } from '../api/boardCache'
import type { BoardTask, Project, TaskStatus } from '../api/types'
import { LinkTaskDialog } from '../components/LinkTaskDialog'
import { ProjectColumn } from '../components/ProjectColumn'
import { ProjectDrawer } from '../components/ProjectDrawer'

const DEFAULT_ESTIMATE_HOURS = 1
const DEFAULT_ALLOWANCE_HOURS = 1

export function BoardPage() {
  const [projects, setProjects] = useState<Project[]>([])
  const [tasks, setTasks] = useState<BoardTask[]>([])
  const [visibleProjectIds, setVisibleProjectIds] = useState<Set<string>>(new Set())
  const [initialized, setInitialized] = useState(false)
  const [drawerOpen, setDrawerOpen] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [creatingProject, setCreatingProject] = useState(false)
  const [busyTaskIds, setBusyTaskIds] = useState<Set<string>>(new Set())
  const [linkingTask, setLinkingTask] = useState<BoardTask | null>(null)
  const [linking, setLinking] = useState(false)

  async function loadAll() {
    try {
      const [projectsResult, tasksResult] = await Promise.all([getProjects(), getBoardTasks()])
      setProjects(projectsResult.projects)
      setTasks(tasksResult.tasks)
      setError(null)

      if (!initialized) {
        const cached = loadVisibleProjectIds()
        const allIds = projectsResult.projects.map((p) => p.projectId)
        const initial = cached ? cached.filter((id) => allIds.includes(id)) : allIds
        setVisibleProjectIds(new Set(initial))
        setInitialized(true)
      }
    } catch {
      setError('Failed to load projects and tasks.')
    }
  }

  useEffect(() => {
    void loadAll()
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [])

  useEffect(() => {
    if (initialized) {
      saveVisibleProjectIds([...visibleProjectIds])
    }
  }, [visibleProjectIds, initialized])

  const projectsById = useMemo(() => new Map(projects.map((p) => [p.projectId, p])), [projects])
  const tasksById = useMemo(() => new Map(tasks.map((t) => [t.taskId, t])), [tasks])

  const visibleProjects = projects.filter((p) => visibleProjectIds.has(p.projectId))

  function tasksForProject(projectId: string, status: TaskStatus) {
    return tasks
      .filter((t) => t.projectId === projectId && t.status === status)
      .sort((a, b) => b.priority - a.priority)
  }

  function resolveLinkedTasks(task: BoardTask) {
    return task.linkedTaskIds
      .map((id) => tasksById.get(id))
      .filter((t): t is BoardTask => t !== undefined)
      .map((t) => ({ task: t, project: projectsById.get(t.projectId) }))
  }

  function withBusy<T>(taskId: string, action: () => Promise<T>): Promise<T> {
    setBusyTaskIds((current) => new Set(current).add(taskId))
    return action().finally(() => {
      setBusyTaskIds((current) => {
        const next = new Set(current)
        next.delete(taskId)
        return next
      })
    })
  }

  function handleToggleProject(projectId: string) {
    setVisibleProjectIds((current) => {
      const next = new Set(current)
      if (next.has(projectId)) {
        next.delete(projectId)
      } else {
        next.add(projectId)
      }
      return next
    })
  }

  function handleSelectAll() {
    setVisibleProjectIds(new Set(projects.map((p) => p.projectId)))
  }

  async function handleCreateProject(name: string) {
    setCreatingProject(true)
    try {
      const created = await createProject({ name })
      const project: Project = { projectId: created.projectId, name: created.name, createdAt: created.createdAt }
      setProjects((current) => [...current, project])
      setVisibleProjectIds((current) => new Set(current).add(project.projectId))
    } catch {
      setError('Failed to create project.')
    } finally {
      setCreatingProject(false)
    }
  }

  async function handleAddTask(projectId: string, status: TaskStatus, name: string) {
    try {
      const created = await createBoardTask({
        name,
        projectId,
        status,
        estimateHours: DEFAULT_ESTIMATE_HOURS,
        allowanceHours: DEFAULT_ALLOWANCE_HOURS,
        priority: 0,
      })
      setTasks((current) => [
        ...current,
        { taskId: created.taskId, name, projectId, status, priority: 0, linkedTaskIds: [] },
      ])
    } catch {
      setError('Failed to add item.')
    }
  }

  async function handleMove(taskId: string, status: TaskStatus) {
    await withBusy(taskId, async () => {
      try {
        await updateTaskStatus(taskId, status)
        setTasks((current) => current.map((t) => (t.taskId === taskId ? { ...t, status } : t)))
      } catch {
        setError('Failed to move item.')
      }
    })
  }

  async function handleRemove(taskId: string) {
    await withBusy(taskId, async () => {
      try {
        await archiveTask(taskId)
        setTasks((current) => current.filter((t) => t.taskId !== taskId).map((t) => ({
          ...t,
          linkedTaskIds: t.linkedTaskIds.filter((id) => id !== taskId),
        })))
      } catch {
        setError('Failed to remove item.')
      }
    })
  }

  function handleOpenLink(task: BoardTask) {
    setLinkingTask(task)
  }

  async function handleConfirmLink(linkedTaskId: string) {
    if (!linkingTask) {
      return
    }
    setLinking(true)
    try {
      await linkTasks(linkingTask.taskId, linkedTaskId)
      setTasks((current) =>
        current.map((t) => {
          if (t.taskId === linkingTask.taskId) {
            return { ...t, linkedTaskIds: [...t.linkedTaskIds, linkedTaskId] }
          }
          if (t.taskId === linkedTaskId) {
            return { ...t, linkedTaskIds: [...t.linkedTaskIds, linkingTask.taskId] }
          }
          return t
        }),
      )
      setLinkingTask(null)
    } catch {
      setError('Failed to link items.')
    } finally {
      setLinking(false)
    }
  }

  async function handleUnlink(taskId: string, linkedTaskId: string) {
    await withBusy(taskId, async () => {
      try {
        await unlinkTasks(taskId, linkedTaskId)
        setTasks((current) =>
          current.map((t) => {
            if (t.taskId === taskId) {
              return { ...t, linkedTaskIds: t.linkedTaskIds.filter((id) => id !== linkedTaskId) }
            }
            if (t.taskId === linkedTaskId) {
              return { ...t, linkedTaskIds: t.linkedTaskIds.filter((id) => id !== taskId) }
            }
            return t
          }),
        )
      } catch {
        setError('Failed to unlink items.')
      }
    })
  }

  const linkCandidates = linkingTask
    ? tasks
        .filter((t) => t.taskId !== linkingTask.taskId && !linkingTask.linkedTaskIds.includes(t.taskId))
        .map((t) => ({ task: t, project: projectsById.get(t.projectId) }))
    : []

  return (
    <section className="board-page">
      <div className="board-header">
        <h1>Board</h1>
        <button type="button" onClick={() => setDrawerOpen(true)}>
          Projects ({visibleProjectIds.size}/{projects.length})
        </button>
      </div>

      {error && <p className="error">{error}</p>}

      {initialized && visibleProjects.length === 0 && (
        <p>No projects selected. Open "Projects" to show or create one.</p>
      )}

      <div className="board-columns">
        {visibleProjects.map((project) => (
          <ProjectColumn
            key={project.projectId}
            project={project}
            backlogTasks={tasksForProject(project.projectId, 'Backlog')}
            inProgressTasks={tasksForProject(project.projectId, 'InProgress')}
            resolveLinkedTasks={resolveLinkedTasks}
            busyTaskIds={busyTaskIds}
            onAddTask={handleAddTask}
            onMove={handleMove}
            onRemove={handleRemove}
            onLink={handleOpenLink}
            onUnlink={handleUnlink}
          />
        ))}
      </div>

      <ProjectDrawer
        open={drawerOpen}
        projects={projects}
        visibleProjectIds={visibleProjectIds}
        onToggleProject={handleToggleProject}
        onSelectAll={handleSelectAll}
        onClose={() => setDrawerOpen(false)}
        onCreateProject={handleCreateProject}
        creatingProject={creatingProject}
      />

      {linkingTask && (
        <LinkTaskDialog
          task={linkingTask}
          candidates={linkCandidates}
          onLink={handleConfirmLink}
          onClose={() => setLinkingTask(null)}
          linking={linking}
        />
      )}
    </section>
  )
}
