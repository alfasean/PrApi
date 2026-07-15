DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'master') THEN
        CREATE SCHEMA master;
    END IF;
END $EF$;
CREATE TABLE IF NOT EXISTS master."__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT pk___ef_migrations_history PRIMARY KEY ("MigrationId")
);

START TRANSACTION;


DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
        IF NOT EXISTS(SELECT 1 FROM pg_namespace WHERE nspname = 'master') THEN
            CREATE SCHEMA master;
        END IF;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE TABLE master.departments (
        id character varying(50) NOT NULL,
        name character varying(100) NOT NULL,
        initial character varying(50) NOT NULL,
        CONSTRAINT pk_departments PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE TABLE master.products (
        id uuid NOT NULL,
        code character varying(50) NOT NULL,
        name character varying(100) NOT NULL,
        unit_price numeric(18,2) NOT NULL,
        category_id uuid,
        CONSTRAINT pk_products PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE TABLE master.roles (
        id character varying(100) NOT NULL,
        name character varying(100) NOT NULL,
        CONSTRAINT pk_roles PRIMARY KEY (id)
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE TABLE master.purchase_requests (
        id uuid NOT NULL,
        request_no character varying(50) NOT NULL,
        po_number character varying(50),
        request_date timestamp with time zone NOT NULL,
        department_id character varying(50) NOT NULL,
        status character varying(50) NOT NULL,
        grand_total numeric(18,2) NOT NULL,
        line_order integer NOT NULL,
        created_at timestamp with time zone NOT NULL,
        created_by_id text,
        updated_at timestamp with time zone,
        updated_by_id text,
        CONSTRAINT pk_purchase_requests PRIMARY KEY (id),
        CONSTRAINT fk_purchase_requests_departments_department_id FOREIGN KEY (department_id) REFERENCES master.departments (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE TABLE master.users (
        id character varying(50) NOT NULL,
        department_id character varying(50) NOT NULL,
        name character varying(100) NOT NULL,
        email character varying(100) NOT NULL,
        CONSTRAINT pk_users PRIMARY KEY (id),
        CONSTRAINT fk_users_departments_department_id FOREIGN KEY (department_id) REFERENCES master.departments (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE TABLE master.stocks (
        id uuid NOT NULL,
        product_id uuid NOT NULL,
        quantity integer NOT NULL,
        CONSTRAINT pk_stocks PRIMARY KEY (id),
        CONSTRAINT fk_stocks_products_product_id FOREIGN KEY (product_id) REFERENCES master.products (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE TABLE master.purchase_request_items (
        id uuid NOT NULL,
        purchase_request_id uuid NOT NULL,
        product_id uuid NOT NULL,
        item_name character varying(100) NOT NULL,
        qty integer NOT NULL,
        price numeric(18,2) NOT NULL,
        total numeric(18,2) NOT NULL,
        CONSTRAINT pk_purchase_request_items PRIMARY KEY (id),
        CONSTRAINT fk_purchase_request_items_products_product_id FOREIGN KEY (product_id) REFERENCES master.products (id) ON DELETE RESTRICT,
        CONSTRAINT fk_purchase_request_items_purchase_requests_purchase_request_id FOREIGN KEY (purchase_request_id) REFERENCES master.purchase_requests (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE TABLE master.purchase_request_line_histories (
        id uuid NOT NULL,
        purchase_request_id uuid NOT NULL,
        type character varying(50) NOT NULL,
        status character varying(50) NOT NULL,
        notes character varying(500),
        action_by_id character varying(50) NOT NULL,
        action_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_purchase_request_line_histories PRIMARY KEY (id),
        CONSTRAINT fk_purchase_request_line_histories_purchase_requests_purchase_ FOREIGN KEY (purchase_request_id) REFERENCES master.purchase_requests (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE TABLE master.purchase_request_lines (
        id uuid NOT NULL,
        purchase_request_id uuid NOT NULL,
        "order" integer NOT NULL,
        type character varying(50) NOT NULL,
        is_completed boolean NOT NULL,
        created_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_purchase_request_lines PRIMARY KEY (id),
        CONSTRAINT fk_purchase_request_lines_purchase_requests_purchase_request_id FOREIGN KEY (purchase_request_id) REFERENCES master.purchase_requests (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE TABLE master.purchase_request_logs (
        id uuid NOT NULL,
        purchase_request_id uuid NOT NULL,
        description character varying(400) NOT NULL,
        action_by_id character varying(50) NOT NULL,
        action_at timestamp with time zone NOT NULL,
        CONSTRAINT pk_purchase_request_logs PRIMARY KEY (id),
        CONSTRAINT fk_purchase_request_logs_purchase_requests_purchase_request_id FOREIGN KEY (purchase_request_id) REFERENCES master.purchase_requests (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE TABLE master.user_role (
        user_id character varying(50) NOT NULL,
        role_id character varying(100) NOT NULL,
        CONSTRAINT pk_user_role PRIMARY KEY (user_id, role_id),
        CONSTRAINT fk_user_role_roles_role_id FOREIGN KEY (role_id) REFERENCES master.roles (id) ON DELETE CASCADE,
        CONSTRAINT fk_user_role_users_user_id FOREIGN KEY (user_id) REFERENCES master.users (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE TABLE master.purchase_request_line_candidates (
        id uuid NOT NULL,
        purchase_request_line_id uuid NOT NULL,
        purchase_request_line_history_id uuid,
        candidate_id character varying(50),
        department_id character varying(50),
        CONSTRAINT pk_purchase_request_line_candidates PRIMARY KEY (id),
        CONSTRAINT fk_purchase_request_line_candidates_purchase_request_lines_pur FOREIGN KEY (purchase_request_line_id) REFERENCES master.purchase_request_lines (id) ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    INSERT INTO master.departments (id, initial, name)
    VALUES ('0101', 'BOD', 'Board of Directors');
    INSERT INTO master.departments (id, initial, name)
    VALUES ('0110', 'Fin', 'Finance');
    INSERT INTO master.departments (id, initial, name)
    VALUES ('0117', 'IT', 'Information Technology');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    INSERT INTO master.products (id, category_id, code, name, unit_price)
    VALUES ('11111111-1111-1111-1111-111111111101', NULL, 'PRD-001', 'Laptop 14 inch', 15000000.0);
    INSERT INTO master.products (id, category_id, code, name, unit_price)
    VALUES ('11111111-1111-1111-1111-111111111102', NULL, 'PRD-002', 'Wireless Mouse', 250000.0);
    INSERT INTO master.products (id, category_id, code, name, unit_price)
    VALUES ('11111111-1111-1111-1111-111111111103', NULL, 'PRD-003', 'Mechanical Keyboard', 750000.0);
    INSERT INTO master.products (id, category_id, code, name, unit_price)
    VALUES ('11111111-1111-1111-1111-111111111104', NULL, 'PRD-004', '27 inch Monitor', 3500000.0);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    INSERT INTO master.roles (id, name)
    VALUES ('approver', 'Approver');
    INSERT INTO master.roles (id, name)
    VALUES ('requester', 'Requester');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    INSERT INTO master.stocks (id, product_id, quantity)
    VALUES ('22222222-2222-2222-2222-222222222201', '11111111-1111-1111-1111-111111111101', 25);
    INSERT INTO master.stocks (id, product_id, quantity)
    VALUES ('22222222-2222-2222-2222-222222222202', '11111111-1111-1111-1111-111111111102', 200);
    INSERT INTO master.stocks (id, product_id, quantity)
    VALUES ('22222222-2222-2222-2222-222222222203', '11111111-1111-1111-1111-111111111103', 100);
    INSERT INTO master.stocks (id, product_id, quantity)
    VALUES ('22222222-2222-2222-2222-222222222204', '11111111-1111-1111-1111-111111111104', 40);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    INSERT INTO master.users (id, department_id, email, name)
    VALUES ('APP01', '0110', 'approver@tob-ins.com', 'Approver User');
    INSERT INTO master.users (id, department_id, email, name)
    VALUES ('REQ01', '0117', 'requester@tob-ins.com', 'Requester User');
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_products_code ON master.products (code);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE INDEX ix_purchase_request_items_product_id ON master.purchase_request_items (product_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE INDEX ix_purchase_request_items_purchase_request_id ON master.purchase_request_items (purchase_request_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE INDEX ix_purchase_request_line_candidates_purchase_request_line_id ON master.purchase_request_line_candidates (purchase_request_line_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE INDEX ix_purchase_request_line_histories_purchase_request_id ON master.purchase_request_line_histories (purchase_request_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE INDEX ix_purchase_request_lines_purchase_request_id ON master.purchase_request_lines (purchase_request_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE INDEX ix_purchase_request_logs_purchase_request_id ON master.purchase_request_logs (purchase_request_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE INDEX ix_purchase_requests_department_id ON master.purchase_requests (department_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_purchase_requests_request_no ON master.purchase_requests (request_no);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_stocks_product_id ON master.stocks (product_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE INDEX ix_user_role_role_id ON master.user_role (role_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE INDEX ix_users_department_id ON master.users (department_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    CREATE UNIQUE INDEX ix_users_email ON master.users (email);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM master."__EFMigrationsHistory" WHERE "MigrationId" = '20260715190351_InitialCreate') THEN
    INSERT INTO master."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20260715190351_InitialCreate', '8.0.6');
    END IF;
END $EF$;
COMMIT;

