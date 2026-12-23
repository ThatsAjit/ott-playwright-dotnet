@details
Feature: Plan comparison and title details
  As a viewer
  I want plans and titles to tell me exactly what I get
  So that I can choose a plan and decide what to watch

  Background:
    Given I open the streaming app

  Scenario: The plans compare price, screens, picture quality and downloads
    When I open the Plans tab
    Then the plan cards are:
      | plan     | price | features                                          |
      | Basic    | ₹199  | 1 screen · HD · no downloads                      |
      | Standard | ₹499  | 2 screens · Full HD · 2 downloads                 |
      | Premium  | ₹799  | 4 screens · 4K + HDR · Premium titles · 5 downloads |

  Scenario: Only the current plan's button is disabled
    When I open the Plans tab
    Then the plan buttons read:
      | Basic    | Current plan    |
      | Standard | Choose Standard |
      | Premium  | Choose Premium  |
    And only the "Basic" plan button is disabled

  Scenario: A movie's details show its year, genre, age rating, plan, cast and running time
    When I open the title "Monsoon Heist"
    Then the detail subtitle reads "2024 · Thriller · 16+ · Basic plan"
    And the detail facts read "Cast: Rhea Kapoor, Dev Mishra · 128 min"

  Scenario: A series' details show the episode length and count
    When I open the title "Little Tigers"
    Then the detail subtitle reads "2023 · Kids · All · Basic plan"
    And the detail facts read "Cast: Animated · 22 min per episode, 24 episodes"

  Scenario: Catalogue cards summarise type, genre, year, rating and age
    Then the card of "Monsoon Heist" reads "Movie · Thriller · 2024 · ★ 8.1 · 16+"
    And the card of "Orbit Station" reads "8 episodes · Sci-Fi · 2025 · ★ 8.7 · 13+"

  Scenario: Sorting by title lists the catalogue from A to Z
    When I sort the catalogue by "title"
    Then the first title shown is "Chef's Table Gurugram"
    And the titles are in alphabetical order

  Scenario: Moving the position slider shows the percentage before saving
    When I open the title "Little Tigers"
    And I start playing the title
    And I move the position slider to 40 percent
    Then the position reads "40%"

  Scenario: Resetting the demo restores the Basic plan and an empty My List
    When I choose the "Premium" plan
    And I open the title "Little Tigers"
    And I toggle the title in My List
    And I reset the demo
    Then the plan badge reads "Plan: Basic"
    And the My List badge shows 0
