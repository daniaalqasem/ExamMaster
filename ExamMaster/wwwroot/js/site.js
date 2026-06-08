let page = 1;
let answers = {};
let search = "";
let sortOrder = "";
let resultDetails = [];


async function loadQuestions() {
    let url = `https://localhost:7103/api/exam/questions?pageNumber=${page}&search=${search}&sortOrder=${sortOrder}`;

    let res = await fetch(url);
    let data = await res.json();

    let container = document.getElementById("questions");
    container.innerHTML = "";

    data.data.forEach(q => {
        let div = document.createElement("div");
        div.className = "question";

        let html = `<h3>${q.text}</h3>`;

        q.options.forEach(o => {
            let checked = answers[q.id] === o.id ? "checked" : "";

            html += `
                <label>
                    <input type="radio"
                        name="q${q.id}"
                        value="${o.id}"
                        ${checked}
                        onchange="answers[${q.id}] = ${o.id}">
                    ${o.text}
                </label>
            `;
        });

        div.innerHTML = html;
        container.appendChild(div);
    });

    window.totalPages = data.totalPages;

    // إعادة التلوين بعد تحميل الصفحة
    applyColoring();
}

//  بحث + ترتيب
function applyFilter() {
    search = document.getElementById("searchBox").value;
    sortOrder = document.getElementById("sortBox").value;
    page = 1;
    loadQuestions();
}

//  التالي
function nextPage() {
    if (page < window.totalPages) {
        page++;
        loadQuestions();
    }
}

//  السابق
function prevPage() {
    if (page > 1) {
        page--;
        loadQuestions();
    }
}

//  إرسال
async function submitExam() {
    let res = await fetch("https://localhost:7103/api/exam/submit", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(answers)
    });

    let result = await res.json();

    document.getElementById("result").innerText = result.score + "%";

    // خزّن التفاصيل في متغيّر عام
    resultDetails = result.details;

    // طبّق التلوين على الصفحة الحالية
    applyColoring();

    alert("تم إرسال الإجابات");
}

// 🎨 دالة التلوين
function applyColoring() {
    if (!resultDetails || resultDetails.length === 0) return;

    resultDetails.forEach(d => {
        let radios = document.getElementsByName("q" + d.questionId);

        radios.forEach(r => {
            if (parseInt(r.value) === d.correctOptionId) {
                r.parentElement.classList.add("correct");
            } else if (parseInt(r.value) === d.userAnswerId) {
                r.parentElement.classList.add("wrong");
            }
        });
    });
}

loadQuestions();
