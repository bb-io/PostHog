SELECT properties.report_id AS report_id,
       distinct_id AS uid,
       properties.$mcp_feedback_summary AS summary
FROM events
WHERE {filters}
  AND properties.environment = {env}
  AND event = {feedback}
  AND created_at < toDateTime64({until}, 6, 'UTC')
  AND position(trim(coalesce(person.properties.email, '')), '@') > 1
  AND lower(arrayElement(splitByChar('@', trim(coalesce(person.properties.email, ''))), -1)) NOT IN ({domain0})
ORDER BY created_at DESC, toString(uuid) DESC
LIMIT {limit}
