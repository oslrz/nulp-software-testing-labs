Feature: Current weather forecast from Open-Meteo
  The public API supplies weather data for valid coordinates and reports invalid input.

  Scenario: Read the current temperature for Kyiv
    When I request current temperature for latitude 50.45 and longitude 30.52
    Then the API returns a timestamp and a numerical temperature in Celsius

  Scenario: Reject a latitude outside the permitted range
    When I request current temperature for latitude 95 and longitude 30.52
    Then the API returns HTTP 400 and explains the latitude error
