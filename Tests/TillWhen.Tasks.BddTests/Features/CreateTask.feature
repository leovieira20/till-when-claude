Feature: Create Task
  As a user
  I want to create a task with a time estimate and an allowance
  So that it shows up in my task allowance queue

Scenario: Creating a task with an explicit estimate and allowance
  When I create a task named "Write proposal" with an estimate of 4 hours and an allowance of 2 hours
  Then the task is created successfully
  And a TaskCreated event is persisted for the task "Write proposal" with an estimate of 4 hours and an allowance of 2 hours

Scenario: Creating a task with the default estimate and allowance
  When I create a task named "Plan sprint" with the default estimate and allowance
  Then the task is created successfully
  And a TaskCreated event is persisted for the task "Plan sprint" with an estimate of 8 hours and an allowance of 8 hours
