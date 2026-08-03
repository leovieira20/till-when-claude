import { useEffect, useMemo, useState } from 'react'
import { archiveTask, completeTask, createBoardTask, createProject, getBoardTasks, getProjects, linkTasks, unlinkTasks, updateTaskStatus } from '../api/client'
import { loadVisibleProjectIds, saveVisibleProjectIds } from '../api/boardCache'
import type { BoardTask, Project, TaskLinkType, TaskStatus } from '../api/types'
import { BlockTaskDialog } from '../components/BlockTaskDialog'
import { LinkTaskDialog } from '../components/LinkTaskDialog'
import { ProjectColumn } from '../components/ProjectColumn'
import { ProjectDrawer } from '../components/ProjectDrawer'

const DEFAULT_ESTIMATE_HOURS = 1
const DEFAULT_ALLOWANCE_HOURS = 1

function invertLinkType(linkType: TaskLinkType): TaskLinkType {
  return linkType === 'Predecessor' ? 'Successor' : 'Predecessor'
}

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
  const [blockingTask, setBlockingTask] = useState<BoardTask | null>(null)
  const [blocking, setBlocking] = useState(false)
  const [hoveredTaskId, setHoveredTaskId] = useState<string | null>(null)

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
      .filter((t) => t.projectId === projectId && (status === 'InProgress' ? (t.status === 'InProgress' || t.status === 'Blocked') : t.status === status))
      .sort((a, b) => b.priority - a.priority)
  }

  function resolveLinkedTasks(task: BoardTask) {
    return task.links
      .map((link) => {
        const linked = tasksById.get(link.taskId)
        return linked ? { task: linked, project: projectsById.get(linked.projectId), linkType: link.linkType } : undefined
      })
      .filter((entry): entry is { task: BoardTask; project: Project | undefined; linkType: TaskLinkType } => entry !== undefined)
  }

  const glowingTaskIds = useMemo(() => {
    if (!hoveredTaskId) {
      return new Set<string>()
    }
    const hovered = tasksById.get(hoveredTaskId)
    if (!hovered || hovered.links.length === 0) {
      return new Set<string>()
    }
    return new Set([hovered.taskId, ...hovered.links.map((l) => l.taskId)])
  }, [hoveredTaskId, tasksById])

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
        { taskId: created.taskId, name, projectId, status, priority: 0, links: [] },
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

  async function handleComplete(taskId: string) {
    await withBusy(taskId, async () => {
      try {
        await completeTask(taskId)
        setTasks((current) => current.filter((t) => t.taskId !== taskId).map((t) => ({
          ...t,
          links: t.links.filter((l) => l.taskId !== taskId),
        })))
      } catch {
        setError('Failed to complete item.')
      }
    })
  }

  function handleOpenBlock(task: BoardTask) {
    setBlockingTask(task)
  }

  async function handleConfirmBlock(reason: string) {
    if (!blockingTask) {
      return
    }
    const taskId = blockingTask.taskId
    setBlocking(true)
    try {
      await updateTaskStatus(taskId, 'Blocked', reason)
      setTasks((current) => current.map((t) => (t.taskId === taskId ? { ...t, status: 'Blocked', blockedReason: reason } : t)))
      setBlockingTask(null)
    } catch {
      setError('Failed to block item.')
    } finally {
      setBlocking(false)
    }
  }

  async function handleStart(taskId: string) {
    await withBusy(taskId, async () => {
      try {
        await updateTaskStatus(taskId, 'InProgress')
        setTasks((current) => current.map((t) => (t.taskId === taskId ? { ...t, status: 'InProgress', blockedReason: null } : t)))
      } catch {
        setError('Failed to start item.')
      }
    })
  }

  async function handleCancelTask(taskId: string) {
    await withBusy(taskId, async () => {
      try {
        await updateTaskStatus(taskId, 'Cancelled')
        setTasks((current) => current.filter((t) => t.taskId !== taskId).map((t) => ({
          ...t,
          links: t.links.filter((l) => l.taskId !== taskId),
        })))
      } catch {
        setError('Failed to cancel item.')
      }
    })
  }

  async function handleRemove(taskId: string) {
    await withBusy(taskId, async () => {
      try {
        await archiveTask(taskId)
        setTasks((current) => current.filter((t) => t.taskId !== taskId).map((t) => ({
          ...t,
          links: t.links.filter((l) => l.taskId !== taskId),
        })))
      } catch {
        setError('Failed to remove item.')
      }
    })
  }

  function handleOpenLink(task: BoardTask) {
    setLinkingTask(task)
  }

  async function handleConfirmLink(linkedTaskId: string, linkType: TaskLinkType) {
    if (!linkingTask) {
      return
    }
    setLinking(true)
    try {
      await linkTasks(linkingTask.taskId, linkedTaskId, linkType)
      setTasks((current) =>
        current.map((t) => {
          if (t.taskId === linkingTask.taskId) {
            return { ...t, links: [...t.links, { taskId: linkedTaskId, linkType }] }
          }
          if (t.taskId === linkedTaskId) {
            return { ...t, links: [...t.links, { taskId: linkingTask.taskId, linkType: invertLinkType(linkType) }] }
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
              return { ...t, links: t.links.filter((l) => l.taskId !== linkedTaskId) }
            }
            if (t.taskId === linkedTaskId) {
              return { ...t, links: t.links.filter((l) => l.taskId !== taskId) }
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
        .filter((t) => t.taskId !== linkingTask.taskId && !linkingTask.links.some((l) => l.taskId === t.taskId))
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
            glowingTaskIds={glowingTaskIds}
            onHoverTask={setHoveredTaskId}
            onAddTask={handleAddTask}
            onMove={handleMove}
            onComplete={handleComplete}
            onRemove={handleRemove}
            onLink={handleOpenLink}
            onUnlink={handleUnlink}
            onBlock={handleOpenBlock}
            onCancelTask={handleCancelTask}
            onStart={handleStart}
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

      {blockingTask && (
        <BlockTaskDialog
          task={blockingTask}
          onConfirm={handleConfirmBlock}
          onCancel={() => setBlockingTask(null)}
          blocking={blocking}
        />
      )}
    </section>
  )
}
