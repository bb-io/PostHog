SELECT uid, argMax(email_now, occurred) AS email,
       arraySort(groupUniqArrayIf(oid, notEmpty(oid))) AS organization_ids,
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
WHERE uid > {after}
  AND position(email_now, '@') > 1
  AND lower(arrayElement(splitByChar('@', email_now), -1)) NOT IN ({domain0})
GROUP BY uid
HAVING last_activity >= toDateTime64({activityFrom}, 6, 'UTC')
ORDER BY uid
LIMIT {limit}
