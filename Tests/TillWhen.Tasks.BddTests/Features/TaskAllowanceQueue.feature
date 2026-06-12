Feature: Task Allowance Queue
  As a user
  I want to see pending task allowances grouped by the day they were created
  So that I can plan how to spend my time

Scenario: Tasks created today are grouped together in the queue
  Given the following tasks have been created today
    | Name           | EstimateHours | AllowanceHours |
    | Write proposal | 4             | 2              |
    | Review PR      | 1             | 1              |
  When I view the task allowance queue
  Then the queue contains a group for today with the following tasks
    | Name           | EstimateHours | AllowanceHours |
    | Write proposal | 4             | 2              |
    | Review PR      | 1             | 1              |

Scenario: Completed tasks no longer appear in the queue
  Given a task named "Write proposal" exists with an estimate of 4 hours and an allowance of 2 hours
  And the task "Write proposal" has already been completed
  When I view the task allowance queue
  Then the task allowance queue does not contain a task named "Write proposal"
