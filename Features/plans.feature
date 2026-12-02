@plans
Feature: Subscription plans
  As a viewer
  I want Premium titles unlocked when I upgrade
  So that I get what I pay for

  Background:
    Given I open the streaming app

  Scenario: A Premium title is locked on the Basic plan
    Then the plan badge reads "Plan: Basic"
    When I open the title "Orbit Station"
    Then playback is locked behind an upgrade

  Scenario: Upgrading to Premium unlocks Premium titles
    When I choose the "Premium" plan
    Then the plan message is "Plan changed to Premium."
    And the "Premium" plan is marked current
    And the plan badge reads "Plan: Premium"
    When I open the title "Orbit Station"
    Then playback is available

  Scenario: Choosing the Standard plan does not unlock Premium titles
    When I choose the "Standard" plan
    Then the plan badge reads "Plan: Standard"
    When I open the title "Painted Rivers"
    Then playback is locked behind an upgrade
