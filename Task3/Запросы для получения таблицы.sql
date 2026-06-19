--Поиск по id контрагента
SELECT
    c.id AS counterparty_id,
    c.name AS counterparty_name,

    d.id AS deal_id,
    d.name AS deal_name,

    ds.id AS stage_id,
    st.name AS stage_name,

    CASE
        WHEN ds.is_primary = TRUE THEN 'Основной'
        ELSE 'Второстепенный'
    END AS stage_type,

    ds.priority,
    ds.status,
    ds.start_date,
    ds.end_date
FROM counterparties c
JOIN deals d
    ON d.counterparty_id = c.id
JOIN deal_stages ds
    ON ds.deal_id = d.id
JOIN stage_types st
    ON st.id = ds.stage_type_id
WHERE c.id = 1
ORDER BY
    d.id,
    ds.is_primary DESC,
    ds.priority;

--Поиск по имени контрагента
SELECT
    c.id AS counterparty_id,
    c.name AS counterparty_name,

    d.id AS deal_id,
    d.name AS deal_name,

    ds.id AS stage_id,
    st.name AS stage_name,

    CASE
        WHEN ds.is_primary = TRUE THEN 'Основной'
        ELSE 'Второстепенный'
    END AS stage_type,

    ds.priority,
    ds.status,
    ds.start_date,
    ds.end_date
FROM counterparties c
JOIN deals d
    ON d.counterparty_id = c.id
JOIN deal_stages ds
    ON ds.deal_id = d.id
JOIN stage_types st
    ON st.id = ds.stage_type_id
WHERE c.name = 'Иван Иванов'
ORDER BY
    d.id,
    ds.is_primary DESC,
    ds.priority;