@browse
Feature: Browsing the catalogue
  As a viewer
  I want to find titles by search, genre, type and rating
  So that I can pick something to watch

  Background:
    Given I open the streaming app

  Scenario: The catalogue lists every title, best rated first
    Then 12 titles are shown
    And the first title shown is "Painted Rivers"

  Scenario: Searching by title or cast filters the catalogue
    When I search the catalogue for "orbit"
    Then the shown titles are:
      | Orbit Station |
    When I search the catalogue for "priya"
    Then the shown titles are:
      | The Last Ledger |

  Scenario: Filtering by genre and type narrows the catalogue
    When I filter the catalogue by genre "Kids"
    Then the shown titles are:
      | Little Tigers |
      | Robo Rangers  |
    When I filter the catalogue by genre "All genres"
    And I filter the catalogue by type "movie"
    Then 5 titles are shown

  Scenario: Sorting by newest puts the 2025 releases first
    When I sort the catalogue by "year"
    Then the first title shown is "Orbit Station"

  Scenario: A search with no matches shows an empty message
    When I search the catalogue for "zzzz"
    Then no titles are shown

  Scenario: Opening a title shows its details
    When I open the title "Monsoon Heist"
    Then the detail panel shows "Monsoon Heist"
    And playback is available

  Scenario: The kids profile only shows titles rated for all ages
    When I switch to the "kids" profile
    Then the shown titles are:
      | Deep Current          |
      | Quantum Kitchen       |
      | Chef's Table Gurugram |
      | Little Tigers         |
      | Robo Rangers          |
