#!/bin/bash
# Creates the Sellers schema as SELLER_APP (the APP_USER) inside XEPDB1.
# The Oracle image runs this only once, when the database volume is still empty.
export NLS_LANG=AMERICAN_AMERICA.AL32UTF8

for script in /opt/sellers/database/0[1-4]_*.sql; do
  echo "Sellers: running $(basename "$script")"
  # The scripts may have Windows line endings; SQL*Plus on Linux expects LF
  tr -d '\r' < "$script" > /tmp/sellers_script.sql
  sqlplus -s -l "${APP_USER}/${APP_USER_PASSWORD}@//localhost/XEPDB1" <<EOF || { echo "Sellers: $(basename "$script") failed"; exit 1; }
WHENEVER SQLERROR EXIT SQL.SQLCODE
SET DEFINE OFF
@/tmp/sellers_script.sql
EXIT
EOF
done

echo "Sellers: schema and demo data created"
