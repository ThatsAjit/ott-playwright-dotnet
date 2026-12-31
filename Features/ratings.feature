@ratings
Feature: Rating titles
  As a subscriber
  I want to rate what I have watched and see my ratings in one place
  So that I can find my favourites again

  Background:
    Given I open the streaming app

  Scenario: A title starts without a rating
    When I open the title "Monsoon Heist"
    Then the rating line reads "Not rated yet"
    And 0 stars are filled
    And there is no button to clear the rating

  Scenario: Rating a title confirms it and shows the rating
    When I rate "Monsoon Heist" 4 stars
    Then the detail message is "You rated Monsoon Heist 4 of 5."
    And the rating line reads "Your rating: 4 of 5"
    And 4 stars are filled
    And the Rated badge shows 1

  Scenario: The rating shows on the catalogue card
    When I rate "Monsoon Heist" 4 stars
    Then the card of "Monsoon Heist" is badged "Rated 4/5"
    And the card of "Zero Hour" has no rating badge

  Scenario: Rating again replaces the earlier rating
    When I rate "Monsoon Heist" 2 stars
    And I rate "Monsoon Heist" 5 stars
    Then the rating line reads "Your rating: 5 of 5"
    And the Rated badge shows 1
    And the Rated tab lists:
      | Monsoon Heist | 5 |

  Scenario: Clearing a rating returns the title to not rated
    When I rate "Monsoon Heist" 3 stars
    And I clear the rating
    Then the detail message is "Rating removed for Monsoon Heist."
    And the rating line reads "Not rated yet"
    And the Rated badge shows 0
    And the card of "Monsoon Heist" has no rating badge

  Scenario: The Rated tab starts empty
    When I open the Rated tab
    Then the Rated tab says "You have not rated anything yet."
    And the Rated badge shows 0

  Scenario: The Rated tab lists rated titles, highest first, with the average
    When I rate "The Last Ledger" 3 stars
    And I rate "Monsoon Heist" 5 stars
    And I rate "Zero Hour" 4 stars
    Then the Rated tab lists:
      | Monsoon Heist   | 5 |
      | Zero Hour       | 4 |
      | The Last Ledger | 3 |
    And the Rated summary reads "3 titles rated, average 4.0 of 5."

  Scenario: Sorting by my rating puts the titles I rated first
    When I rate "Laugh Lines" 3 stars
    And I rate "Zero Hour" 5 stars
    And I sort the catalogue by "mine"
    Then the first titles shown are:
      | Zero Hour      |
      | Laugh Lines    |
      | Painted Rivers |

  Scenario: A locked Premium title cannot be rated
    When I open the title "Orbit Station"
    Then the rating stars are disabled
    And the rating hint reads "Upgrade to Premium to rate this title."

  Scenario: Upgrading to Premium lets a Premium title be rated
    When I choose the "Premium" plan
    And I rate "Orbit Station" 5 stars
    Then the detail message is "You rated Orbit Station 5 of 5."
    And the card of "Orbit Station" is badged "Rated 5/5"

  Scenario: The kids profile only lists ratings of all-ages titles
    When I rate "Monsoon Heist" 4 stars
    And I rate "Little Tigers" 5 stars
    And I switch to the "kids" profile
    Then the Rated tab lists:
      | Little Tigers | 5 |
    And the Rated badge shows 1
    And the Rated summary reads "1 title rated, average 5.0 of 5."

  Scenario: Resetting the demo clears every rating
    When I rate "Monsoon Heist" 4 stars
    And I reset the demo
    Then the Rated badge shows 0
    And the card of "Monsoon Heist" has no rating badge
