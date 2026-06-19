CREATE TABLE counterparties (
    id BIGSERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE deals (
    id BIGSERIAL PRIMARY KEY,
    counterparty_id BIGINT NOT NULL,
    name VARCHAR(255) NOT NULL,
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_deals_counterparty
        FOREIGN KEY (counterparty_id)
        REFERENCES counterparties(id)
        ON DELETE CASCADE
);

CREATE TABLE stage_types (
    id BIGSERIAL PRIMARY KEY,
    name VARCHAR(255) NOT NULL UNIQUE,
    description TEXT
);

CREATE TABLE deal_stages (
    id BIGSERIAL PRIMARY KEY,
    deal_id BIGINT NOT NULL,
    stage_type_id BIGINT NOT NULL,

    is_primary BOOLEAN NOT NULL DEFAULT FALSE,
    priority INT NOT NULL,
    status VARCHAR(50) NOT NULL,

    start_date DATE NOT NULL,
    end_date DATE,

    CONSTRAINT fk_deal_stages_deal
        FOREIGN KEY (deal_id)
        REFERENCES deals(id)
        ON DELETE CASCADE,

    CONSTRAINT fk_deal_stages_stage_type
        FOREIGN KEY (stage_type_id)
        REFERENCES stage_types(id),

    CONSTRAINT chk_deal_stages_priority
        CHECK (priority > 0),

    CONSTRAINT chk_deal_stages_dates
        CHECK (end_date IS NULL OR end_date >= start_date)
);

CREATE UNIQUE INDEX uq_deal_primary_stage
ON deal_stages(deal_id)
WHERE is_primary = TRUE;