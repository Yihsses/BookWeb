

var BOOK_METADATA = [];
var STARTBOOKID = -1; //全域變數大寫


// Validate the input when the Save button is clicked
$(document).ready(function () {
    $("ul.fieldlist").removeAttr("hidden"); //避免剛開始跳出window的temple
    var validator = $("#bookForm").kendoValidator({
            rules: {
                checkdate: function (input) {return checkformvalid(input,'bought_datepicker')}
            },messages:{
                checkdate:function(input){
                    return input.data("msg") || "日期格式輸入錯誤"
                }
            }
        }
    ).data("kendoValidator"); //宣告驗證器範圍是id=bookForm的容器 然後用.data("kendoValidator") 獲取被綁定的元件

    loadBookData();

    STARTBOOKID = findValidBookId()

     $("#book_class").kendoDropDownList({
        dataTextField: "text",
        dataValueField: "value",
        dataSource: bookClassData,
        index: 0, 
        change: onChange,
    });


    // $("#book_class").data("kendoDropDownList").select(0)

    $('#book_publisher').kendoTextBox(); //  $('#book_publisher' , id)
    $("#bought_datepicker").kendoDatePicker({
        value: new Date(new Date().getFullYear(), new Date().getMonth(), new Date().getDate()),
        format: "yyyy/MM/dd",
        require: "test"
    }); //宣告這個元件是kendoDatePicker()
    $("#book_name").kendoTextBox();
    $('#book_author').kendoTextBox();
    $("#book_grid").kendoGrid({
        dataSource: {
            data: BOOK_METADATA,
            schema: {
                model: {
                    fields: { //宣告欄位型別
                        BookId: { type: "int" },
                        BookName: { type: "string" },
                        BookClassName: { type: "string" },
                        BookAuthor: { type: "string" },
                        BookBoughtDate: { type: "string" }
                    }
                }
            },
            pageSize: 20,
        },
        toolbar: kendo.template("<div class='book-grid-toolbar'><input class='book-grid-search' placeholder='我想要找......' type='text'></input></div>"),
        height: 550,
        sortable: true,
        pageable: {
            input: true,
            numeric: false
        },
        columns: [ //宣告欄位
            { field: "BookId", title: "書籍編號", width: "10%" },
            { field: "BookName", title: "書籍名稱", width: "50%" },
            { field: "BookClassName", title: "書籍種類", width: "10%" },
            { field: "BookAuthor", title: "作者", width: "15%" },
            { field: "BookBoughtDate", title: "購買日期", width: "15%" },
            { command: { text: "刪除", click: deleteBook }, title: " ", width: "120px" }
        ]

    });

    $(document).on("input", ".book-grid-search", function () { //處理搜尋欄上的輸入事件 與$().區別是
        search();
    });

    $(".btn-quick-add-book").click(function (e) {
        e.preventDefault();
        window.location.href = "./quickbook.html";
    });

    var addBookWindow = $(".fieldlist").kendoWindow({
        width: 500,
        height: 800,
        title: "新增書籍",
        visible: false,     // 預設不顯示
        modal: true,//不可更改背面
        close : function(){
            cleanAddBookWindow()
        }
    }).data("kendoWindow")

    

    $(".btn-add-book").click(function (e) {
        e.preventDefault();
        addBookWindow.open();               // 開啟視窗
        addBookWindow.wrapper.css("top", "0px");  // 貼齊畫面頂端
        addBookWindow.center()
        // print('中斷點')
    });

    $(".btn-send-book").on("click", function (e) {
        e.preventDefault();
        if (validator.validate()) {
            $("#confirm").remove(); //每一次彈出確認視窗都會拿body裡面的confirm去做 開完都會被刪掉 
            $("body").append('<div id="confirm"></div>'); //所以要再新增一個到body
            $("#confirm").kendoConfirm({
                size: "medium",
                title: "資料確認",
                content: `確定資料無誤嗎？`,
                messages:{
                    okText: "確認",
                    cancel: "取消",
                }
            }).data("kendoConfirm").result.done(function(){
                var Data = {
                    BookAuthor: $('#book_author').data('kendoTextBox').value(), //用ID 去取值 如果用 .就是用class 
                    BookBoughtDate: kendo.toString($('#bought_datepicker').data("kendoDatePicker").value(), "yyyy-MM-dd"),
                    BookClassId: $("#book_class").data("kendoDropDownList").value(),
                    BookClassName: $("#book_class").data("kendoDropDownList").text(),
                    BookId: STARTBOOKID,
                    BookName: $("#book_name").data("kendoTextBox").value(),
                    BookPublisher: $('#book_publisher').val()
                };

                STARTBOOKID += 1 //更新key bookid
                BOOK_METADATA.push(Data); //資料推送進去

                localStorage.setItem("bookData", JSON.stringify(BOOK_METADATA));

                refreshBookGrid(); //刷新表單

                addBookWindow.close(); //關閉彈出視窗
                utility.showNotify("新增成功");
            }).fail(function(){
                utility.showNotify("使用者取消");
            });
        } else {
            utility.showNotify("新增失敗");
        }

    });

})

function loadBookData() { //從localstorage取得資料
    BOOK_METADATA = JSON.parse(localStorage.getItem("bookData"));
    if (BOOK_METADATA == null) {
        BOOK_METADATA = bookDataTemp;
        localStorage.setItem("bookData", JSON.stringify(BOOK_METADATA));
    }
}

/**
 * //kendoDropDownList的變動事件處理
 */
function onChange(e) { //前面加名稱 onChangeBookClass
    $('.book-image').attr("src", "image/" + $('#book_class :selected').val() + ".jpg"); //用ID會比較好
}



/**
 * //刪除書籍
 */ 

function deleteBook(e) {
    e.preventDefault()
    var dataItem = this.dataItem($(e.currentTarget).closest("tr"));
    $("#confirm").remove(); //刪除視窗是從body裡的confirm 去修改的 每一次打開都會刪除掉 所以要新增回來 否則會有錯誤
    $("body").append('<div id="confirm"></div>');
    $("#confirm").kendoConfirm({
        size: "medium",
        title: "刪除確認",
        content: `確定要刪除「${dataItem.BookName}」嗎？`,
        messages:{
            okText: "確認",
            cancel: "取消",
        }
    }).data("kendoConfirm").result.done(function(){
        BOOK_METADATA = BOOK_METADATA.filter(function(book) {
            return book.BookId !== dataItem.BookId;
        });        
        localStorage.setItem("bookData", JSON.stringify(BOOK_METADATA));
        refreshBookGrid();
        utility.showNotify("刪除成功");
    }).fail(function(){
        console.log("User rejected");
    });
}
//to do
/**
 * //表單資料更新
 */
function refreshBookGrid() {
    var grid = $("#book_grid").data("kendoGrid");
    grid.dataSource.data(BOOK_METADATA);  // 直接更新 Grid 的資料來源
}
/**
 * //篩選BookName,BookId,BookClassName,BookAuthor只要有包含keyword的資料就顯示
 */
function search() {
    var keyword = $(".book-grid-search").val().toLowerCase(); // 取得使用者輸入並轉小寫
    var grid = $("#book_grid").data("kendoGrid");

    grid.dataSource.filter({
        logic: "or", //讓下面多個條件用OR做合併
        filters: [
            { field: "BookName", operator: "contains", value: keyword } ,
            { field: "BookId", operator: "contains", value: keyword },
            { field: "BookClassName", operator: "contains", value: keyword },
            { field: "BookAuthor", operator: "contains", value: keyword },
            { field: "BookBoughtDate", operator: "contains", value: keyword }
        ]
    });
}
function loadBookData() {
    BOOK_METADATA = JSON.parse(localStorage.getItem("bookData"));
    if (BOOK_METADATA == null) {
        BOOK_METADATA = bookDataTemp;
        localStorage.setItem("bookData", JSON.stringify(BOOK_METADATA));
    }
}

/**
 * //找出目前最大可使用的ValidBookId
 */ 

/**
 * 清空彈出視窗textbox的值只保留日期
 */
function cleanAddBookWindow() {
        $("#book_class").data("kendoDropDownList").select(0)
        $('.book-image').attr("src", "image/" + $('#book_class :selected').val() + ".jpg") //先取得元件(class = book-image) 然後修改圖片src的屬性  kendoDropDownList 的value就是圖片的名稱
        $('#book_author').data('kendoTextBox').value(''), //用ID 去取值 如果用 .就是用class 
        $("#book_name").data("kendoTextBox").value(''),
        $('#book_publisher').val('')
}
