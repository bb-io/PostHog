# Blackbird.io PostHog

<!-- begin docs -->

Use PostHog to sync Blackbird Fly production feedback and product activity into an internal system. The app reads the Fly event schema. The destination connector owns all writes.

## Connection

Select your PostHog Cloud region (Europe or United States), then enter your numeric project ID and a personal API key with `query:read` access.

## Actions

- **Search MCP recommendations** finds feedback from users and agents to triage as tickets. See what happened, which tools were involved and what improvements the reporter suggested.
- **Search user activity** identifies users who may need follow-up. See their last activity date, MCP tool calls in the past 30 days, total product activities and the organizations they’ve used.
- **Search organization activity** aggregates customer engagement by organizations. See how many users contributed, when each customer was last active and how often they called MCP tools.

### Fetching large amounts of data

Use a variable and a loop to run search action with with **Continuation token** and the same settings. A complete search leaves token empty in the action outputs.

## Events

**On MCP recommendation received** returns **Ticket ID** (PostHog report ID), **User ID** and **Summary**. The first poll establishes a baseline. Each poll rechecks the preceding ten minutes for late arrivals and remembers only the polling timestamp and recent ticket IDs. It returns up to 100 new reports per poll. Use the search action for backfills and recovery, matching **Ticket ID** to **Report ID** in the search results.

**On multiple items polled** is a debug trigger. Every poll, including the first, repeats the two newest matching production MCP recommendations, even if unchanged. **Item ID** is the report ID, **Text** is the summary and **Index** starts at 1 for the newest report. Each match can start a Flight. Disable the test Bird when finished to stop recurring Flights.

<!-- end docs -->
