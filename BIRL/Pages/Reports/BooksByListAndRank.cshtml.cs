using Microsoft.AspNetCore.Mvc.Rendering;
using NPOI.SS.Formula.Functions;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using static NPOI.HSSF.Util.HSSFColor;

public enum NullType
{
    Any,
    [Display(Name = "Is Null")]
    IsNull,
    [Display(Name = "Not Null")]
    NotNull
}

namespace BIRL.Pages.Reports
{
    public class BooksByListAndRankModelItem
    {
        public string ListName;
        public int ListId;
        public string ListDescription;
        public int? Rank;
        public int NumBooks;
        public int? Qty;
        public string OwnerId;
    }
    public class BooksByListAndRankModel : BasePageModel
    {
        public BooksByListAndRankModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<BooksByListAndRankModel> logger)
            : base(context, configuration, authorizationService, options, logger) { }

        public const string List_Asc_Sort = "List_Asc_Sort";
        public const string List_Desc_Sort = "List_Desc_Sort";
        public const string Rank_Asc_Sort = "Rank_Asc_Sort";
        public const string Rank_Desc_Sort = "Rank_Desc_Sort";
        public const string NumBooks_Asc_Sort = "NumBooks_Asc_Sort";
        public const string NumBooks_Desc_Sort = "NumBooks_Desc_Sort";

        public string ListSort { get; set; } = List_Desc_Sort;
        public string RankSort { get; set; } = Rank_Desc_Sort;
        public string NumBooksSort { get; set; } = NumBooks_Asc_Sort;

        [BindProperty(SupportsGet = true)]
        public string sortOrder { get; set; }

        public SelectList filterList { get; set; }

        [BindProperty(SupportsGet = true), Display(Name = "List")]
        public int selectedList { get; set; }

        [BindProperty(SupportsGet = true), Display(Name = "Rank")]
        public NullType rankList { get; set; }

        [BindProperty(SupportsGet = true), Display(Name = "Qty")]
        public NullType qtyList { get; set; }

        public BooksByListAndRankModelItem[] items;
        public async Task<IActionResult> OnGetAsync()
        {
            filterList = new SelectList(_context.Lists.Where(l => l.Ownerid.Equals(DataOwner)).OrderBy(l => l.Listname).ToList(), nameof(List.Listid), nameof(List.Listname));
            
            IQueryable<BooksByListAndRankModelItem> qryReport = from lists in _context.Lists.Select(l => new { l.Listid, l.Ownerid })
                                                                join listLinks in _context.Bookslistslinks
                                                                on new { lists.Ownerid, lists.Listid } equals new { listLinks.Ownerid, listLinks.Listid } into linksGrp
                                                                from link in linksGrp.DefaultIfEmpty()
                                                                select new { lists, link } into listGrp
                                                                group listGrp by new { listGrp.lists.Listid, listGrp.link.Rank, listGrp.lists.Ownerid } into grp
                                                                select new
                                                                {
                                                                    grp.Key.Listid,
                                                                    grp.Key.Rank,
                                                                    NumBooks = grp.Count(g => g.link != null),
                                                                    grp.Key.Ownerid
                                                                } into grp2
                                                                join lists in _context.Lists.Include(l => l.ListsQtys) on new { grp2.Listid, grp2.Ownerid } equals new { lists.Listid, lists.Ownerid } into grp3
                                                                from theJoin in grp3
                                                                where theJoin.Ownerid.Equals(DataOwner)
                                                                orderby theJoin.Listname, (grp2.Rank == null) descending, grp2.Rank
                                                                select new BooksByListAndRankModelItem
                                                                {
                                                                    ListName = theJoin.Listname,
                                                                    ListId = theJoin.Listid,
                                                                    ListDescription = theJoin.Description,
                                                                    Rank = grp2.Rank,
                                                                    NumBooks = grp2.NumBooks,
                                                                    Qty = theJoin.ListsQtys.FirstOrDefault(q => q.Rank == grp2.Rank).Qty,
                                                                    OwnerId = grp2.Ownerid
                                                                };

            /*
            Generated SQL:
            SELECT "l0"."LISTNAME" "ListName", "l0"."LISTID" "ListId", "l0"."DESCRIPTION" "ListDescription", "s"."Rank", "s"."NumBooks", (
                SELECT "l1"."QTY"
                FROM "BIRL"."LISTS_QTY" "l1"
                WHERE (((("l0"."LISTID" = "l1"."LISTID") AND ("l0"."OWNERID" = "l1"."OWNERID"))) AND ("l1"."RANK" = "s"."Rank"))
                FETCH FIRST 1 ROWS ONLY) "Qty", "s"."Ownerid" "OwnerId"
            FROM (
                SELECT "l"."LISTID" "Listid", "b"."RANK" "Rank", COUNT(CASE
                    WHEN (("b"."BOOKID" IS NOT NULL AND "b"."LISTID" IS NOT NULL) AND ("b"."OWNERID" IS NOT NULL)) THEN 1
                END) "NumBooks", "l"."OWNERID" "Ownerid"
                FROM "BIRL"."LISTS" "l"
                LEFT JOIN "BIRL"."BOOKSLISTSLINK" "b" ON (("l"."OWNERID" = "b"."OWNERID") AND ("l"."LISTID" = "b"."LISTID"))
                GROUP BY "l"."LISTID", "b"."RANK", "l"."OWNERID"
            ) "s"
            INNER JOIN "BIRL"."LISTS" "l0" ON (("s"."Listid" = "l0"."LISTID") AND ("s"."Ownerid" = "l0"."OWNERID"))
            WHERE "l0"."OWNERID" = :p_DataOwner
            ORDER BY "l0"."LISTNAME", CASE
                WHEN "s"."Rank" IS NULL THEN 1
                ELSE 0
            END DESC, "s"."Rank"
            */

            if (selectedList > 0)
            {
                qryReport = qryReport.Where(l => l.ListId == selectedList);
            }

            qryReport = rankList switch
            {
                NullType.IsNull => qryReport.Where(l => l.Rank == null),
                NullType.NotNull => qryReport.Where(l => l.Rank != null),
                _ => qryReport
            };

            qryReport = qtyList switch
            {
                NullType.IsNull => qryReport.Where(l => l.Qty == null),
                NullType.NotNull => qryReport.Where(l => l.Qty != null),
                _ => qryReport
            };

            if (!string.IsNullOrEmpty(sortOrder))
            {
                //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

                ListSort = sortOrder == List_Asc_Sort ? List_Desc_Sort : List_Asc_Sort;
                RankSort = sortOrder == Rank_Asc_Sort ? Rank_Desc_Sort : Rank_Asc_Sort;
                NumBooksSort = sortOrder == NumBooks_Asc_Sort ? NumBooks_Desc_Sort : NumBooks_Asc_Sort;

                qryReport = sortOrder switch
                {
                    List_Asc_Sort => qryReport.OrderBy(l => l.ListName).ThenByDescending(l => l.Rank == null).ThenBy(l => l.Rank),
                    List_Desc_Sort => qryReport.OrderByDescending(l => l.ListName).ThenByDescending(l => l.Rank == null).ThenBy(l => l.Rank),
                    Rank_Asc_Sort => qryReport.OrderBy(l => l.ListName).ThenByDescending(l => l.Rank == null).ThenBy(l => l.Rank),
                    Rank_Desc_Sort => qryReport.OrderBy(l => l.ListName).ThenByDescending(l => l.Rank != null).ThenByDescending(l => l.Rank),
                    NumBooks_Asc_Sort => qryReport.OrderBy(l => l.ListName).ThenBy(l => l.NumBooks),
                    NumBooks_Desc_Sort => qryReport.OrderBy(l => l.ListName).ThenByDescending(l => l.NumBooks),
                    _ => null //Invalid sortOrder parameter
                };

                if (qryReport is null)
                {
                    return NotFound();
                }
            }

            _logger.LogInformation("OnGet BooksByListAndRank:\n{sql}", qryReport.ToQueryString());

            items = await qryReport.AsNoTracking().ToArrayAsync();

            return Page();
        }
    }
}
