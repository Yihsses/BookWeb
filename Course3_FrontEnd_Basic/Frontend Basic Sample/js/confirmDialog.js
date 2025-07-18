
    $("#confirm").kendoConfirm({
        size: "medium",
        title: "刪除確認",
        content: `確定要刪除「${dataItem.BookName}」嗎？`,
        messages:{
            okText: "確認",
            cancel: "取消",
        }
    }).data("kendoConfirm").result.done(function(){
        BOOK_METADATA = BOOK_METADATA.filter(book => book.BookId !== dataItem.BookId);
        localStorage.setItem("bookData", JSON.stringify(BOOK_METADATA));
        refreshBookGrid();
        utility.showNotify("刪除成功");
    }).fail(function(){
        console.log("User rejected");
    });