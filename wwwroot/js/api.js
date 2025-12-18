const apiBase = 'https://localhost:7217/api';

/**
 * Book function
 */
async function getAllBooks(endpoint) {
 
    const res = await fetch(`${apiBase}/${endpoint}`);

    try {
        if (!res.ok) {
            throw new Error("Failed to fetch books");
        }

       return await res.json(); // receive List<Book>

    } catch (error) {
        console.error("Error loading books:", error);
        alert("Unable to load books.");
    }
}
async function putBookData(endpoint, book) {

    await fetch(`${apiBase}/${endpoint}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(book)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error("Update failed");
            }
            alert("Book updated successfully");
            window.location.href = "books.html";
        })
        .catch(error => {
            console.error(error);
            alert("Error updating book");
        });
}

async function addBookData(endpoint, book) {

    await fetch(`${apiBase}/${endpoint}`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(book)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error("Update failed");
            }
            alert("Book updated successfully");
            window.location.href = "books.html";
        })
        .catch(error => {
            console.error(error);
            alert("Error updating book");
        });
}

async function removeBookData(endpoint, id) {
    await fetch(`${apiBase}/${endpoint}/${id}`, {
        method: "DELETE",
        headers: {
            "Content-Type": "application/json"
        }
    })
        .then(response => {
            if (!response.ok) {
                throw new Error("Delete failed");
            }
            alert("Book deleted successfully");
            window.location.href = "books.html";
        })
        .catch(error => {
            console.error(error);
            alert("Error deleting book");
        });
}
/**
 *  Book function End
 */


/**
 * Member function
 */
async function getAllMembers(endpoint) {
  
    const res = await fetch(`${apiBase}/${endpoint}`);

    try {
        if (!res.ok) {
            throw new Error("Failed to fetch members");
        }

        return await res.json(); // receive List<Member>

    } catch (error) {
        console.error("Error loading members:", error);
        alert("Unable to load members.");
    }
}
async function putMemberData(endpoint, member) {

    await fetch(`${apiBase}/${endpoint}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(member)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error("Update failed");
            }
            alert("Member updated successfully");
            window.location.href = "members.html";
        })
        .catch(error => {
            console.error(error);
            alert("Error updating member");
        });
}
async function addMemberData(endpoint, member) {

    await fetch(`${apiBase}/${endpoint}`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(member)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error("Update failed");
            }
            alert("Member updated successfully");
            window.location.href = "members.html";
        })
        .catch(error => {
            console.error(error);
            alert("Error updating member");
        });
}
async function removeMemberData(endpoint, id) {
  
    await fetch(`${apiBase}/${endpoint}/${id}`, {
        method: "DELETE",
        headers: {
            "Content-Type": "application/json"
        }
    })
        .then(response => {
            if (!response.ok) {
                throw new Error("Delete failed");
            }
            alert("Member deleted successfully");
            window.location.href = "members.html";
        })
        .catch(error => {
            console.error(error);
            alert("Error deleting member");
        });
}
/**
 * Member function End
 */

/**
 * Borrow function
 */

async function getAllBorrow(endpoint) {
    const res = await fetch(`${apiBase}/${endpoint}`);
    
    try {
        if (!res.ok) {
            throw new Error("Failed to fetch borrow list");
        }

        return await res.json(); // receive List<Member>

    } catch (error) {
        console.error("Error loading borrow list:", error);
        alert("Unable to load borrow list.");
    }
}

function formatDateTime(dateString) {
    if (!dateString) return "-";

    const d = new Date(dateString);
    return `${String(d.getDate()).padStart(2, "0")}-` +
        `${String(d.getMonth() + 1).padStart(2, "0")}-` +
        `${d.getFullYear()} ` +
        `${String(d.getHours()).padStart(2, "0")}:` +
        `${String(d.getMinutes()).padStart(2, "0")}`;
}
function isReturnDateValid(borrowDate, returnDate) {
    if (!borrowDate || !returnDate) return true; // allow empty return date

    return new Date(returnDate) >= new Date(borrowDate);
}

function saveBorrowDate(endpoint, cell, borrowingId, value) {
    fetch(`${apiBase}/${endpoint}/${borrowingId}/borrow-date`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(value)
    })
        .then(() => {
            cell.innerHTML = formatDateTime(value);
        })
        .catch(() => {
            alert("Failed to update borrow date");
        });
}
function saveReturnDate(endpoint, cell, borrowingId, value, borrowDate) {
    if (!isReturnDateValid(borrowDate, value)) {
        alert("Return date must be after borrow date");
        return;
    }
    fetch(`${apiBase}/${endpoint}/${borrowingId}/return-date`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(value)
    })
        .then(() => {
            cell.innerHTML = formatDateTime(value);
        })
        .catch(() => {
            alert("Failed to update borrow date");
        });
}
async function saveBorrowData(endpoint, borrowing) {
    debugger;
    await fetch(`${apiBase}/${endpoint}`, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(borrowing)
    })
        .then(response => {
            if (!response.ok) {
                throw new Error("Update failed");
            }
            alert("Borrowing data updated successfully");
            window.location.href = "borrow.html";
        })
        .catch(error => {
            console.error(error);
            alert("Error updating borrowing data");
        });
}
/**
 * Borrow function End
 */
