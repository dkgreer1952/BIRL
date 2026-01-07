SELECT "a0"."AUTHORID" "AuthorId", "a0"."AUTHORNAME" "AuthorName", "a0"."AKA" "Aka", "a0"."BORN" "Born", "a0"."DIED" "Died", "a0"."DESCRIPTION" "Description", "a0"."OWNERID" "Ownerid", "s"."numbooks" "NumBooks"
FROM (
    SELECT "a"."AUTHORID" "Authorid", "a"."OWNERID" "Ownerid", COUNT(CASE
        WHEN (("b"."BOOKID" IS NOT NULL AND "b"."AUTHORID" IS NOT NULL) AND ("b"."OWNERID" IS NOT NULL)) THEN 1
    END) "numbooks"
    FROM "BIRL"."AUTHORS" "a"
    LEFT JOIN "BIRL"."BOOKSAUTHORSLINK" "b" ON (("a"."OWNERID" = "b"."OWNERID") AND ("a"."AUTHORID" = "b"."AUTHORID"))
    GROUP BY "a"."AUTHORID", "a"."OWNERID"
) "s"
INNER JOIN "BIRL"."AUTHORS" "a0" ON (("s"."Authorid" = "a0"."AUTHORID") AND ("s"."Ownerid" = "a0"."OWNERID"))
WHERE (("a0"."OWNERID" = :p_DataOwner) AND ((("a0"."AUTHORNAME" >= :p_str1) AND (SUBSTR("a0"."AUTHORNAME", 1, LENGTH(:p_str2)) <= :p_str2))))
ORDER BY "a0"."AUTHORNAME"
