SELECT a.org_key AS organization_id,
       coalesce(b.observed_users, 0) AS eligible_users,
       coalesce(b.calls_30d, 0) AS tool_calls_30d,
       coalesce(b.calls_total, 0) AS total_tool_calls,
       coalesce(b.activities, 0) AS total_activities,
       if(coalesce(b.activities, 0) = 0, NULL, b.last_activity) AS last_product_activity
FROM (
    SELECT DISTINCT coalesce(nullIf(properties.organization_id, ''), nullIf($group_0, '')) AS org_key
    FROM events
    WHERE properties.environment = {env}
      AND startsWith(distinct_id, 'user_')
      AND timestamp < toDateTime64({until}, 6, 'UTC')
      AND org_key > {after}
) a
LEFT JOIN (
    SELECT oid, uniqExact(uid) AS observed_users,
           countIf(ev = {mcp} AND occurred >= toDateTime64({since}, 6, 'UTC')) AS calls_30d,
           countIf(ev = {mcp}) AS calls_total,
           countIf(ev IN ({act0}, {act1}, {act2})) AS activities,
           if(countIf(ev IN ({act0}, {act1}, {act2})) = 0, NULL,
              maxIf(occurred, ev IN ({act0}, {act1}, {act2}))) AS last_activity
    FROM (
        SELECT e.uid, e.pid, e.oid, e.ev, e.occurred,
               coalesce(nullIf(trim(p.properties.email), ''), nullIf(trim(e.email_then), ''), '') AS email_now
        FROM (
        SELECT distinct_id AS uid, person_id AS pid,
               coalesce(nullIf(properties.organization_id, ''), nullIf($group_0, '')) AS oid,
               event AS ev, timestamp AS occurred, person.properties.email AS email_then
        FROM events
        WHERE {filters}
          AND properties.environment = {env}
          AND startsWith(distinct_id, 'user_')
          AND timestamp < toDateTime64({until}, 6, 'UTC')
        ) e
        LEFT JOIN persons p ON p.id = e.pid
    ) eligible
    WHERE oid > {after}
      AND position(email_now, '@') > 1
      AND lower(arrayElement(splitByChar('@', email_now), -1)) NOT IN ({domain0})
    GROUP BY oid
) b ON a.org_key = b.oid
WHERE b.activities > 0 AND b.last_activity >= toDateTime64({activityFrom}, 6, 'UTC')
ORDER BY a.org_key
LIMIT {limit}
