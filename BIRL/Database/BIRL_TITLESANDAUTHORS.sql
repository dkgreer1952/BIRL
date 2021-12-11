--utl_raw.cast_to_nvarchar2(listagg(utl_raw.cast_to_raw(c2), utl_raw.cast_to_raw(N','))

    select bookid, title, listagg(cast(author as varchar2(255)), '; ') within group (order by author) as author, genreid as genre, edition, firstpublished, published, hardcover, paperback, kindle, nook, acquired, read, isbn, have, comments, description, thumbnail_url, preview_url, moddate, OwnerId
        from
        (
            Select books.BOOKID, TITLE, AUTHORS.AUTHOR, EDITION, FIRSTPUBLISHED, PUBLISHED, booksgenrelink.genreid,
                   HARDCOVER, PAPERBACK,Kindle, Nook, acquired,read,isbn, DECODE(acquired, null, null, 'X') as HAVE,
                   comments, dbms_lob.substr(books.description,500) as description,
                   thumbnail_url, preview_url, books.moddate, books.OwnerId
              From BOOKS, AUTHORS, BOOKSAUTHORSLINK, booksgenrelink
             Where BOOKS.BOOKID = BOOKSAUTHORSLINK.BOOKID(+)
               And BOOKS.Ownerid = BOOKSAUTHORSLINK.OWNERID(+)
               And BOOKSAUTHORSLINK.AUTHORID = AUTHORS.AUTHORID(+)
               And BOOKSAUTHORSLINK.Ownerid = AUTHORS.OWNERID(+)
               And BOOKS.BOOKID = booksgenrelink.bookid(+)
               And BOOKS.OWNERID = booksgenrelink.ownerid(+)
         )
         group by bookid, title, genreid, edition, firstpublished, published, hardcover, paperback, kindle, nook, acquired, read, isbn, have, comments, description, thumbnail_url, preview_url, moddate, OwnerId
