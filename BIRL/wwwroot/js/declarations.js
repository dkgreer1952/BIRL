const broadcastChannel = 'DataChanged';
var dataItems;
(function (dataItems) {
    dataItems["DataOwner"] = "DataOwner";
    dataItems["Book"] = "Book";
    dataItems["Author"] = "Author";
    dataItems["Booklist"] = "Booklist";
    dataItems["Genre"] = "Genre";
    dataItems["Configuration"] = "Configuration";
    dataItems["FilterGroup"] = "FilterGroup";
    dataItems["BooksAuthorsLink"] = "BooksAuthorsLink";
    dataItems["BooksListsLink"] = "BooksListsLink";
    dataItems["BooksGenresLink"] = "BooksGenresLink";
    dataItems["BookAttribute"] = "data-updatebooks";
})(dataItems || (dataItems = {}));
class BIRLMessage {
    constructor(type, action, id, owner) {
        this.type = type;
        this.action = action;
        this.id = id;
        this.owner = owner;
    }
}
var dataActions;
(function (dataActions) {
    dataActions["Added"] = "Added";
    dataActions["Updated"] = "Updated";
    dataActions["Deleted"] = "Deleted";
})(dataActions || (dataActions = {}));
export { broadcastChannel, BIRLMessage, dataItems, dataActions };
//# sourceMappingURL=declarations.js.map