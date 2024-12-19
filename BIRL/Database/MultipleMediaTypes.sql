select * from BIRL_TITLESANDAUTHORS where bookid in
(
    select a.bookid
    from 
    (
        select 
        t.bookid,
        nvl2(t.hardcover, 1, 0) +
        nvl2(t.paperback, 1, 0) +
        nvl2(t.kindle, 1, 0) +
        nvl2(t.nook, 1, 0) as mediacount
        from BOOKS t
        where t.ownerid = BIRL.BIRL_TITLESANDAUTHORS.OwnerId
    ) a
    where a.mediacount > 1
)
and OwnerId = 'kathy'
order by moddate desc
