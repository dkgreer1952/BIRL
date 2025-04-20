const broadcastChannel = 'DataChanged'

enum dataItems {
    DataOwner = "DataOwner",
    Book = "Book",
    Author = "Author",
    Booklist = "Booklist",
    Genre = "Genre",
    Configuration = "Configuration",
    FilterGroup = "FilterGroup",
    BooksAuthorsLink = "BooksAuthorsLink",
    BooksListsLink = "BooksListsLink",
    BooksGenresLink = "BooksGenresLink",
    BookAttribute = "data-updatebooks"
}

class BIRLMessage {

    type: string
    action: string
    id: number
    owner: string
    constructor(type :string, action :string, id :number, owner :string) {
        this.type = type;
        this.action = action;
        this.id = id;
        this.owner = owner;
    }
}
enum dataActions {
    Added = "Added",
    Updated = "Updated",
    Deleted = "Deleted"
}

export { broadcastChannel, BIRLMessage, dataItems, dataActions }
