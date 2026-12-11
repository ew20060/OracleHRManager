-- ==========================================
-- 1. Package Specification: emptools
-- ==========================================
CREATE OR REPLACE PACKAGE emptools IS
    FUNCTION getSal(p_empno NUMBER) RETURN NUMBER;
    FUNCTION raiseSal(p_empno NUMBER, p_percent NUMBER) RETURN NUMBER;
    PROCEDURE listByDept(p_deptno NUMBER);
    PROCEDURE deleteEmp(p_empno NUMBER);
END emptools;
/

-- ==========================================
-- 2. Package Body: emptools
-- ==========================================
CREATE OR REPLACE PACKAGE BODY emptools IS

    FUNCTION getSal(p_empno NUMBER) RETURN NUMBER IS
        v_sal emp.sal%TYPE;
    BEGIN
        SELECT sal INTO v_sal FROM emp WHERE empno = p_empno;
        RETURN v_sal;
    EXCEPTION
        WHEN NO_DATA_FOUND THEN
            RETURN NULL;
    END getSal;

    FUNCTION raiseSal(p_empno NUMBER, p_percent NUMBER) RETURN NUMBER IS
    BEGIN
        UPDATE emp
           SET sal = sal * (1 + p_percent / 100)
         WHERE empno = p_empno;

        IF SQL%FOUND THEN
            COMMIT;
            RETURN 1;
        ELSE
            RETURN 0;
        END IF;
    END raiseSal;

    PROCEDURE listByDept(p_deptno NUMBER) IS
        CURSOR emp_cursor(p_dno NUMBER) IS
            SELECT ename, sal FROM emp WHERE deptno = p_dno;
    BEGIN
        FOR e IN emp_cursor(p_deptno) LOOP
            DBMS_OUTPUT.PUT_LINE(e.ename || ',' || e.sal);
        END LOOP;
    END listByDept;

    PROCEDURE deleteEmp(p_empno NUMBER) IS
    BEGIN
        DELETE FROM emp WHERE empno = p_empno;
        COMMIT;
    END deleteEmp;

END emptools;
/

-- ==========================================
-- 3. Trigger: 禁止降薪業務邏輯防呆 (ORA-20001)
-- ==========================================
CREATE OR REPLACE TRIGGER trg_check_sal
BEFORE UPDATE OF sal ON emp
FOR EACH ROW
BEGIN
    IF :NEW.sal < :OLD.sal THEN
        RAISE_APPLICATION_ERROR(
            -20001,
            '錯誤:薪水不能越調越低!舊薪水:' || :OLD.sal || '新薪水:' || :NEW.sal
        );
    END IF;
END;
/

-- ==========================================
-- 4. View: 部門 10 員工檢視表
-- ==========================================
CREATE OR REPLACE VIEW v_emp_dept10 AS
SELECT empno, ename, job, deptno
  FROM emp
 WHERE deptno = 10;