select t.bookid, t.title, t.preview_url, t.book_cover from BOOKS t
where t.ownerid='keith' and t.bookid=37 for update
