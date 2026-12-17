@booker
Feature: Booking lifecycle in Restful Booker
  The practice API allows a booking to be created, read, updated and deleted.

  Scenario: Manage a booking created by this test
    Given I have a Restful Booker auth token
    When I create a booking with valid details
    Then the API returns the new booking ID and its details
    When I fetch the new booking
    Then the returned booking matches the original details
    When I replace the booking details
    Then the update response and a fresh read contain the changed details
    When I delete the booking
    Then a fresh read returns 404
