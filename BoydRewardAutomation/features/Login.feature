Feature: Login

Scenario: Successful Login to Boyd Rewards
    Then the user should be redirected to page "rewards.boydgaming.com"
    Then the user clicks on text "Login"
    Then the user enters valid credentials
    