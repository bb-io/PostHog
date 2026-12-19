SELECT properties.report_id AS report_id, toString(uuid) AS event_id,
       created_at AS received, timestamp AS submitted,
       distinct_id AS uid, person.properties.email AS author_email,
       coalesce(nullIf(properties.organization_id, ''), nullIf($group_0, '')) AS oid,
       properties.$mcp_feedback_summary AS summary,
       properties.$mcp_feedback_details AS details,
       properties.$mcp_feedback_friction_points AS friction_points,
       properties.$mcp_feedback_suggested_improvement AS suggested_improvement,
       properties.feedback_category AS category, properties.feedback_source AS source,
       properties.$mcp_feedback_type AS feedback_type, properties.related_tools AS related_tools,
       properties.feedback_verification AS verification
FROM events
WHERE {filters}
  AND properties.environment = {env}
  AND event = {feedback}
  AND created_at < toDateTime64({until}, 6, 'UTC')
  AND (created_at > toDateTime64({afterTime}, 6, 'UTC')
       OR (created_at = toDateTime64({afterTime}, 6, 'UTC') AND toString(uuid) > {afterId}))
  AND position(trim(coalesce(person.properties.email, '')), '@') > 1
  AND lower(arrayElement(splitByChar('@', trim(coalesce(person.properties.email, ''))), -1)) NOT IN ({domain0})
ORDER BY created_at, toString(uuid)
LIMIT {limit}
