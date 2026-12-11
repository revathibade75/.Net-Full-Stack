
/* =========================
   TECHNICAL SKILLS ARRAY
========================= */

const skills = [
    {
        name: "HTML",
        category: "Web Development",
        icon: "H"
    },
    {
        name: "CSS",
        category: "Web Development",
        icon: "C"
    },
    {
        name: "JavaScript",
        category: "Programming",
        icon: "JS"
    },
    {
        name: "Python",
        category: "Programming",
        icon: "Py"
    },
    {
        name: "Java",
        category: "Programming",
        icon: "J"
    },
    {
        name: "C Programming",
        category: "Programming",
        icon: "C"
    },
    {
        name: "C++",
        category: "Programming",
        icon: "C+"
    },
    {
        name: "C#",
        category: "Programming",
        icon: "C#"
    },
    {
        name: "React JS",
        category: "Frontend Framework",
        icon: "R"
    },
    {
        name: "Node JS",
        category: "Backend Development",
        icon: "N"
    },
    {
        name: "SQL",
        category: "Database",
        icon: "DB"
    },
    {
        name: "MongoDB",
        category: "Database",
        icon: "M"
    },
    {
        name: "Spring Boot",
        category: "Backend Framework",
        icon: "SB"
    },
    {
        name: "Bootstrap",
        category: "CSS Framework",
        icon: "B"
    },
    {
        name: "Git and GitHub",
        category: "Version Control",
        icon: "G"
    }
];


/* =========================
   HTML ELEMENT REFERENCES
========================= */

const skillList = document.getElementById("skillList");

const searchInput = document.getElementById("searchInput");

const resultCount = document.getElementById("resultCount");

const emptyMessage = document.getElementById("emptyMessage");


/* =========================
   DISPLAY SKILLS FUNCTION
========================= */

function displaySkills(skillArray) {

    skillList.innerHTML = "";

    skillArray.forEach(function(skill) {

        const card = document.createElement("div");

        card.className = "skill-card";

        card.innerHTML = `
            <div class="skill-icon">${skill.icon}</div>

            <div class="skill-details">
                <h3>${skill.name}</h3>
                <p>${skill.category}</p>
            </div>
        `;

        skillList.appendChild(card);

    });

    // Update result count
    resultCount.textContent =
        `Showing ${skillArray.length} of ${skills.length} skills`;

    // Show or hide empty message
    if (skillArray.length === 0) {

        emptyMessage.style.display = "block";

    } else {

        emptyMessage.style.display = "none";

    }
}


/* =========================
   SEARCH FUNCTION
========================= */

function searchSkills() {

    const searchValue = searchInput.value
        .toLowerCase()
        .trim();

    const filteredSkills = skills.filter(function(skill) {

        return (
            skill.name.toLowerCase().includes(searchValue) ||
            skill.category.toLowerCase().includes(searchValue)
        );

    });

    displaySkills(filteredSkills);
}


/* =========================
   CLEAR SEARCH FUNCTION
========================= */

function clearSearch() {

    searchInput.value = "";

    displaySkills(skills);

    searchInput.focus();
}


/* =========================
   INITIAL DISPLAY
========================= */

displaySkills(skills);
