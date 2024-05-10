--Size on disk
select sum(bytes)/1024/1024 size_in_mb from dba_data_files;

--Total space used
select sum(bytes)/1024/1024 size_in_mb from dba_segments;

--Space used by owner
select owner, sum(bytes)/1024/1024 Size_MB from dba_segments
group  by owner;
