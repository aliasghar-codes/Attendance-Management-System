const addForm = document.querySelector("#add-student-form");
const findFormOfUpdate = document.querySelector("#find-student-form");
const updateForm = document.querySelector("#update-student-form");
const deleteForm = document.querySelector("#delete-student-form");

addForm.addEventListener("submit", e => {

    e.preventDefault();
    const formData = new FormData(addForm);

    fetch('/api/teacherApi/AddStudent', {
        method: 'POST',
        body: formData
    })
        .then(response => {
            return response.json().then(data => ({ ok: response.ok, data }));
        })
        .then(({ ok, data }) => {
            if (ok) {
                alert("Student added successfully");
                addForm.reset();
            } else {
                console.log(data);
            }
        })
        .catch(error => {
            alert("Duplicate Roll no is not allowed");
        });
})

findFormOfUpdate.addEventListener("submit", e => {

    e.preventDefault();
    const formData = new FormData(findFormOfUpdate);

    fetch('/api/teacherApi/FindStudent', {
        method: 'POST',
        body: formData
    })
        .then(response => {
            return response.json().then(data => ({ ok: response.ok, data }));
        })
        .then(({ ok, data }) => {
            if (ok) {
                findFormOfUpdate.reset();
                updateForm.style.display = "block";
                document.getElementById("name").value = data.name;
                document.getElementById("class").value = data.class;
                document.getElementById("rollNo").value = data.rollNo;
                document.getElementById("section").value = data.section;
            } else {
                alert(data.message);
            }
        })
        .catch(error => {
            alert("Error occured");
        });
});

updateForm.addEventListener("submit", e => {

    e.preventDefault();
    const formData = new FormData(updateForm); console.log(formData)

    fetch('/api/teacherApi/UpdateStudent', {
        method: 'POST',
        body: formData
    })
        .then(response => {
            return response.json().then(data => ({ ok: response.ok, data }));
        })
        .then(({ ok, data }) => {
            if (ok) {
                updateForm.reset();
                updateForm.style.display = "none";
                alert(data.message);
            } else {
                console.log(data);
                alert(data.title);
            }
        })
        .catch(error => {
            alert("Error occured");
        });
});

deleteForm.addEventListener("submit", e => {

    e.preventDefault();
    const formData = new FormData(deleteForm);

    fetch('/api/teacherApi/DeleteStudent', {
        method: 'POST',
        body: formData
    })
        .then(response => {
            return response.json().then(data => ({ ok: response.ok, data }));
        })
        .then(({ ok, data }) => {
            if (ok) {
                deleteForm.reset();
                alert("Student deleted successfully");
            } else {
                alert(data.message);
            }
        })
        .catch(error => {
            alert("Error occured");
        });
});