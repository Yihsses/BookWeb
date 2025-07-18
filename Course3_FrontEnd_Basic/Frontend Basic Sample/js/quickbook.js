var INCREMENTALCOUNTER = 0;
var BOOK_METADATA = [];
var BOOKFORMVALIDATOR = $("#book_item_container").kendoValidator().data("kendoValidator")
$(document).ready(function () {
    var addvlidator = $(".quickaddform").kendoValidator({
        rules: {
            checkdate: function (input) { return checkformvalid(input, 'default_bought_datepicker') }
        },
        messages: {
            checkdate: function (input) {
                return input.data("msg") || "輸入格式錯誤";
            }
        }
    }).data("kendoValidator");


    $("#default_book_class").kendoDropDownList({
        dataTextField: "text",
        dataValueField: "value",
        dataSource: bookClassData,
        optionLabel: "請選擇",
        index: 0,
        select: function (e) {
            var index = e.item.index();
            var value = this.dataItem(e.item.index())
        }
    });
    $("#default_bought_datepicker").kendoDatePicker({
        value: new Date(new Date().getFullYear(), new Date().getMonth(), new Date().getDate()),
        format: "yyyy/MM/dd",
    });

    loadBookData();
    appendBookItem();



    $("#btn_add_item").click(function (e) {
        $("#confirm").remove(); //每一次彈出確認視窗都會拿body裡面的confirm去做開完都會被刪掉 
        $("body").append('<div id="confirm"></div>'); //所以要再新增一個到body
        e.preventDefault();
        if (addvlidator.validate()) {
            $("#confirm").kendoConfirm({
                size: "medium",
                title: "資料確認",
                content: "確定資料無誤嗎？",
                messages: {
                    okText: "確認",
                    cancel: "取消"
                }
            }).data("kendoConfirm").result.done(function () {
                appendBookItem();
                utility.showNotify("新增成功");
            }).fail(function () {
                utility.showNotify("使用者取消");
            });

        } else {
            utility.showNotify("新增失敗");
        }

    });

    $(document).on("click", ".btnDeleteItem", function (e) {
        e.preventDefault()
        $("#confirm").remove(); //每一次彈出確認視窗都會拿body裡面的confirm去做開完都會被刪掉 
        $("body").append('<div id="confirm"></div>'); //所以要再新增一個到body
        $("#confirm").kendoConfirm({
            size: "medium",
            title: "資料確認",
            content: "確定要刪除嗎？",
            messages: {
                okText: "確認",
                cancel: "取消"
            }
        }).data("kendoConfirm").result.done(function () {
            e.target.closest(".row").remove();
            utility.showNotify("刪除成功");
        }).fail(function () {
            utility.showNotify("使用者取消");
        });

    });

    $(".btn-add-book").click(function (e) {
        e.preventDefault()
        $("#confirm").remove(); //每一次彈出確認視窗都會拿body裡面的confirm去做開完都會被刪掉 
        $("body").append('<div id="confirm"></div>'); //所以要再新增一個到body
        var isopenalert = 0
        var startbookid = findValidBookId()
        $("#confirm").kendoConfirm({
            size: "medium",
            title: "資料確認",
            content: "確定資料無誤嗎？",
            messages: {
                okText: "確認",
                cancel: "取消"
            }
        }).data("kendoConfirm").result.done(function () {
            $.each($("#book_item_container>.row"), function (indexInArray, valueOfElement) {
            
                if (BOOKFORMVALIDATOR.validate()) {
                    var dropdown = $("#default_book_class").data("kendoDropDownList");
                    var date = valueOfElement.children[4].children[1].children[0].children[0].value.split('/')
                    var dataSourceData = dropdown.dataSource.data();
                    var dataItem = null;
                    //取得我的動態欄位dropdown選到的是哪一個
                    for (var i = 0; i < dataSourceData.length; i++) {
                        if (dataSourceData[i].text === valueOfElement.children[0].innerText.split('\n')[1]) { //拿動態新增的欄位去比較我的新增欄位的value
                            dataItem = dataSourceData[i];
                            break;
                        }
                    }
                    debugger
                    var Data = {
                        BookAuthor: $("[data-identify='bookauthor']").eq(indexInArray).kendoTextBox().data('kendoTextBox').value(),
                        BookBoughtDate: date[0] + '-' + date[1] + '-' + date[2],
                        BookClassId: dataItem.value,
                        BookClassName: dataItem.text,
                        BookId: startbookid,
                        BookName: $("[data-identify='bookName']").eq(indexInArray).kendoTextBox().data('kendoTextBox').value(), //.eq用法 在同一個集合裡面 eq(index) 取第index個
                        BookPublisher: $("[data-identify='book_publisher']").eq(indexInArray).kendoTextBox().data('kendoTextBox').value()
                    }
                    startbookid += 1
                    var allBooks = JSON.parse(localStorage.getItem("bookData")) || [];
                    
                    allBooks.push(Data);
                    localStorage.setItem("bookData", JSON.stringify(allBooks));
                    if (isopenalert == 0) {
                        alert("新增成功");
                        isopenalert = 1
                        location.reload();
                    }
                } else {
                    alert("新增失敗")
                    return false
                }
            });

        }).fail(function () {
            utility.showNotify("使用者取消");
        });

    });
});

function loadBookData() {
    BOOK_METADATA = JSON.parse(localStorage.getItem("bookData"));
    if (BOOK_METADATA == null) {
        BOOK_METADATA = bookDataTemp;
        localStorage.setItem("bookData", JSON.stringify(BOOK_METADATA));
    }
}

function appendBookItem() {
    INCREMENTALCOUNTER += 1;
    // Kendo Template kendo 樣板 
    // https://docs.telerik.com/kendo-ui/api/javascript/kendo/methods/template 
    var template = kendo.template($("#quickBookFormTemplate").html());
    var result = template({ id: INCREMENTALCOUNTER });
    var default_book_name = $("#default_book_name").kendoTextBox().data('kendoTextBox').value()
    var default_book_author = $("#default_book_author").kendoTextBox().data('kendoTextBox').value()
    var default_book_publisher = $("#default_book_publisher").kendoTextBox().data('kendoTextBox').value()
    var default_bought_datepicker = kendo.toString($("#default_bought_datepicker").data('kendoDatePicker').value(), "yyyy-MM-dd")
    $("#book_item_container").append(result);
    var $lastBookClass = $("[data-identify='bookclass']").last();
    $lastBookClass.kendoDropDownList({
        dataTextField: "text",
        dataValueField: "value",
        dataSource: bookClassData,
        optionLabel: "請選擇"
    });
    var selectedValue = $("#default_book_class").data("kendoDropDownList").value();

    $lastBookClass.data("kendoDropDownList").value(selectedValue);

    //動態新增欄位修改他們的name屬性讓每一個欄位的name不會相同後面加上identity number 以防驗證器失效
    $("[data-identify='bookboughtdate']").last().kendoDatePicker({
        value: new Date(new Date().getFullYear(), new Date().getMonth(), new Date().getDate()),
        format: "yyyy/MM/dd",
    }).data('kendoDatePicker').value(default_bought_datepicker)
    $("[data-identify='bookboughtdate']").last().attr("name", 'boughtdatepicker_' + INCREMENTALCOUNTER);

    $("[data-identify='bookName']").last().kendoTextBox().data('kendoTextBox').value(default_book_name)
    $("[data-identify='bookName']").last().attr("name", 'bookName_' + INCREMENTALCOUNTER);

    $("[data-identify='bookauthor']").last().kendoTextBox().data('kendoTextBox').value(default_book_author)
    $("[data-identify='bookauthor']").last().attr("name", 'bookauthor_' + INCREMENTALCOUNTER);;

    $("[data-identify='book_publisher']").last().kendoTextBox().data('kendoTextBox').value(default_book_publisher)
    $("[data-identify='book_publisher']").last().attr("name", 'book_publisher_' + INCREMENTALCOUNTER);;

    $("[data-identify='bookclass']").last().attr("name", 'bookclass_' + INCREMENTALCOUNTER);;


    BOOKFORMVALIDATOR = $("#book_item_container").kendoValidator({
        rules: {
            checkdate: function (input) {
                var boughtdatepicker_name = null
                try {
                    if (input[0].name.split('_')[0] == 'boughtdatepicker') {
                        boughtdatepicker_name = input[0].name.split('_')[0] + '_' + input[0].name.split('_')[1]
                    }
                } catch {

                }
            
                return checkformvalid(input, boughtdatepicker_name)
            }
        },
        messages: {
            checkdate: function (input) {
                return input.data("msg") || "輸入格式錯誤";
            }
        }
    }).data("kendoValidator");
    //Try These
    //$(".book-name").last().val($("#default_book_name").val());
    //$("[name='bookName';]").last().val($("#default_book_name").val());
}