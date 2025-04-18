//function ShowImageList(CheckListId, AuditDate, BranchCode, Location) {
//    window.open("http://localhost:50292/Branch/ViewMore", '_blank');

//}

//var styles = `<!DOCTYPE html>

//        <head>
//            <meta charset="utf-8" />
//            <meta name="viewport" content="width=device-width, initial-scale=1.0" />
//            <title>Audit Details</title>
//            <style>
//  @media print {


//            body {
//                -webkit-print-color-adjust: exact;             
//                  page-break-after: always;        
//            background-color: none;
//            padding: 20px;
//            }

//            .no-print {
//                display: none;
//            }
//            table {
//    border-collapse: collapse;
//    width: 100%; 
//}


//            @page {
//                size: A4 portrait;

//                -webkit-print-color-adjust: exact;
//              font-family: 'Times New Roman', Times, serif, sans-serif;
//                  page-break-after: always;

//                    border:2px solid black;
//                header,
//                footer {
//                    display: none;
//                }



//            }

//            header,
//            footer {
//                display: none;
//            }

//        }


//        body {
//             -webkit-print-color-adjust: exact;
//            font-family: 'Times New Roman', Times, serif, sans-serif;
//            background-color: none;
//            padding: 20px;

//            margin: 20px;


//        }


//            </style>

//        </head>`

//document.getElementById("btnpdf").addEventListener("click", () => {

//    var datadiv = document.getElementById("pdfexport");
//    //const hideFrame = document.createElement("iframe");
//    //var popupwin = window.open('', '_blank', 'width=200', 'height=200', 'left:100', 'top:100');

//    popupwin.document.open();
//    popupwin.document.write(styles + datadiv.innerHTML);

//    var imgUrl = document.getElementById('imgUrl').value;
//    setTimeout(function () {
//        popupwin.print();


//    }, 2000);
//    var pdf = new jsPDF();
//    pdf.addImage(imgUrl, 'JPEG', 15, 15, 150, 125);

//    popupwin.focus();
//    popupwin.close();
//    return true;
//});

//function MakePDf() {
//    $("#loaderdiv").show()

//    var htmlElement = document.getElementById('pdfexport').innerHTML;
//    var branchname = $("#branchname").text();
//    var branchcode = $("#branchcode").text();

//    $.ajax({
//        url: '/BranchNew/Makepdf',
//        type: "POST",
//        data: JSON.stringify({ htmlContent: htmlElement }),
//        contentType: "application/json; charset=utf-8",
//        xhrFields: { responseType: 'blob' }, // Ensures binary response
//        success: function (data, status, xhr) {
//            $("#loaderdiv").hide()
//            const blob = new Blob([data], { type: "application/pdf" });
//            const link = document.createElement('a');
//            link.href = window.URL.createObjectURL(blob);
//            link.download = branchname + "-" + branchcode + '.pdf';
//            document.body.appendChild(link);
//            link.click();
//            document.body.removeChild(link);
//        },
//        error: function (xhr, status, error) {
//            $("#loaderdiv").hide()
//            alert("Error: " + error);
//        }
//    });



//}


function MakePDf() {
    const element = document.getElementById("pdfexport");

    // Get dynamic values
    var branchname = $("#branchname").text().trim();
    var branchcode = $("#branchcode").text().trim();

    // Clean filename
    var filename = (branchname + "-" + branchcode + '.pdf').replace(/[\/:*?"<>|]/g, "_");

    // Show loader
    $("#loaderdivTop").show();

    // Delay to ensure rendering/visibility

    html2pdf().from(element).set({
        margin: 5,
        filename: filename,
        image: { type: 'jpeg', quality: 1 },
        html2canvas: {
            scale: window.devicePixelRatio || 2,
            useCORS: true,
            //allowTaint: false,
            //logging: false,
            // backgroundColor: '#ffffff'
        },
        jsPDF: {
            unit: 'mm',
            format: 'a3',
            orientation: 'portrait',
            // autoPaging: true,
            //compressPDF: false
        }
    }).save().then(() => {
        $("#loaderdivTop").hide(); // Hide loader on success
    }).catch((error) => {
        console.error("PDF Generation Error:", error);
        $("#loaderdivTop").hide(); // Hide loader on failure
        alert("Failed to generate PDF.");
    });
    ; // Short delay to ensure content is fully rendered
}


