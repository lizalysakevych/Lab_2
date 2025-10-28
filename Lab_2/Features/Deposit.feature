Feature: Banking Project - Customer Deposit
  As a bank customer
  I want to login and deposit money
  So that my account balance increases

  Scenario: Successful deposit into account
    Given I open the banking project site
    When I login as "Harry Potter"
    And I select account "1004"
    And I deposit "500"
    Then My balance should be increased by "500"

