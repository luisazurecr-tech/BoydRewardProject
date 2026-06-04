Feature: Login

Scenario: Successful Login to Boyd Rewards
    Given the user is redirected to page "www.amazon.com"
    Then the user clicks on text "Hello, sign in"
    Then the user enter text "<email>" in element with attribute "id" equal to "ap_email_login"
    Then the user clicks on element with attribute "id" equal to "continue"
    Then the user enter text "<password>" in element with attribute "id" equal to "ap_password"
    Then the user clicks on element with attribute "id" equal to "signInSubmit"

    Examples: 
    | email                | password |
    | testacount@gmail.com | 123456   |