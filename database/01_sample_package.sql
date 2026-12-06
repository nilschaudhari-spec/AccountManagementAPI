-- Sample package matching AccountRepository. Run as the application schema owner.
-- Create a least-privilege runtime user and grant ONLY EXECUTE (see bottom).

CREATE TABLE ACCOUNTS (
    ACCOUNT_ID   NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    HOLDER_NAME  VARCHAR2(100) NOT NULL,
    BALANCE      NUMBER(18,2)  DEFAULT 0 NOT NULL CHECK (BALANCE >= 0),
    STATUS       VARCHAR2(20)  DEFAULT 'ACTIVE' NOT NULL,
    CREATED_AT   TIMESTAMP     DEFAULT SYSTIMESTAMP NOT NULL
);

CREATE OR REPLACE PACKAGE PKG_ACCOUNT AS
    PROCEDURE GET_ACCOUNT(p_account_id IN NUMBER, p_result OUT SYS_REFCURSOR);
    PROCEDURE CREATE_ACCOUNT(p_holder_name IN VARCHAR2, p_opening_balance IN NUMBER, p_account_id OUT NUMBER);
END PKG_ACCOUNT;
/

CREATE OR REPLACE PACKAGE BODY PKG_ACCOUNT AS
    PROCEDURE GET_ACCOUNT(p_account_id IN NUMBER, p_result OUT SYS_REFCURSOR) IS
    BEGIN
        OPEN p_result FOR
            SELECT ACCOUNT_ID, HOLDER_NAME, BALANCE, STATUS, CREATED_AT
              FROM ACCOUNTS
             WHERE ACCOUNT_ID = p_account_id;
    END;

    PROCEDURE CREATE_ACCOUNT(p_holder_name IN VARCHAR2, p_opening_balance IN NUMBER, p_account_id OUT NUMBER) IS
    BEGIN
        IF p_opening_balance < 0 THEN
            RAISE_APPLICATION_ERROR(-20001, 'Opening balance cannot be negative');
        END IF;
        INSERT INTO ACCOUNTS (HOLDER_NAME, BALANCE) VALUES (p_holder_name, p_opening_balance)
        RETURNING ACCOUNT_ID INTO p_account_id;
    END;
END PKG_ACCOUNT;
/

-- Least privilege: the API user can only execute the package, not touch tables.
-- CREATE USER ams_app IDENTIFIED BY "<strong-secret>";
-- GRANT CREATE SESSION TO ams_app;
-- GRANT EXECUTE ON PKG_ACCOUNT TO ams_app;
