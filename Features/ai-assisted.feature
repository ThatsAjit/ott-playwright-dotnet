@ai
Feature: AI-assisted execution
  As an automation engineer
  I want broken locators repaired at run time and failures explained
  So that UI drift costs less maintenance

  Background:
    Given I open the streaming app

  Scenario: A search field whose locator no longer matches is healed or served from cache and the filter still works
    When I search the catalogue for "orbit" through the legacy locator
    Then the shown titles are:
      | Orbit Station |
    And at most 1 locator was healed in this scenario
    And the heal cache holds a replacement for "#catalogue-search-legacy"

  Scenario: Two broken locators are healed while saving a title and opening the plans
    When I open the title "The Last Ledger"
    And I add the title to My List through the legacy locator
    And I open the Plans tab through the legacy locator
    Then the My List badge shows 1
    And the "Basic" plan is marked current
    And 2 locators were healed in this scenario

  Scenario: A healed locator is cached and reused instead of being healed again
    When I search the catalogue for "quan" through the legacy locator
    And I search the catalogue for "quantum" through the legacy locator
    Then at most 1 locator was healed in this scenario
    And the heal cache holds a replacement for "#catalogue-search-legacy"
