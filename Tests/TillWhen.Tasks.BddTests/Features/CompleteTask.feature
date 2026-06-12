Feature: Complete Task
  As a user
  I want to mark a task as done
  So that it disappears from my task allowance queue

Scenario: Completing a pending task removes it from the queue
  Given a task named "Write proposal" exists with an estimate of 4 hours and an allowance of 2 hours
  When I complete the task "Write proposal"
  Then completing the task succeeds
  And a TaskCompleted event is persisted for the task "Write proposal"

Scenario: Completing a task that does not exist
  When I complete a task with an unknown id
  Then completing the task fails with not found

Scenario: Completing a task that is already done
  Given a task named "Write proposal" exists with an estimate of 4 hours and an allowance of 2 hours
  And the task "Write proposal" has already been completed
  When I complete the task "Write proposal"
  Then completing the task fails with conflict
