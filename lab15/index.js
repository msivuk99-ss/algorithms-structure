const beforeA = {
  "Вступ": [],
  "Математика": [],
  "ООП": ["Вступ"],
  "Бази даних": ["Вступ"],
  "Алгоритми": ["Вступ", "Математика"],
  "Вебтехнології": ["ООП", "Бази даних"],
  "Курсовий": ["Алгоритми", "Вебтехнології"]
};

const afterA = {
  "Вступ": ["ООП", "Бази даних", "Алгоритми"],
  "Математика": ["Алгоритми"],
  "ООП": ["Вебтехнології"],
  "Бази даних": ["Вебтехнології"],
  "Алгоритми": ["Курсовий"],
  "Вебтехнології": ["Курсовий"],
  "Курсовий": []
};

const beforeB = {
  "Вступ": [],
  "Математика": [],
  "ООП": ["Вступ"],
  "Бази даних": ["Вступ", "Вебтехнології"],
  "Алгоритми": ["Вступ", "Математика"],
  "Вебтехнології": ["ООП", "Бази даних"],
  "Курсовий": ["Алгоритми", "Вебтехнології"]
};

const afterB = {
  "Вступ": ["ООП", "Бази даних", "Алгоритми"],
  "Математика": ["Алгоритми"],
  "ООП": ["Вебтехнології"],
  "Бази даних": ["Вебтехнології"],
  "Алгоритми": ["Курсовий"],
  "Вебтехнології": ["Курсовий", "Бази даних"],
  "Курсовий": []
};

function topoSort(before, after) {
  const incoming = {};
  for (const subject in before) {
    incoming[subject] = before[subject].length;
  }

  const queue = [];
  for (const subject in incoming) {
    if (incoming[subject] === 0) {
      queue.push(subject);
    }
  }

  const order = [];
  while (queue.length > 0) {
    const v = queue.shift();
    order.push(v);

    for (const next of after[v]) {
      incoming[next]--;
      if (incoming[next] === 0) {
        queue.push(next);
      }
    }
  }

  return order;
}

function hasCycle(before, after) {
  const order = topoSort(before, after);
  return order.length !== Object.keys(before).length;
}

console.log("Набір А:");
console.log("Порядок:", topoSort(beforeA, afterA));
console.log("Цикл:", hasCycle(beforeA, afterA));

console.log("\nНабір Б:");
console.log("Порядок:", topoSort(beforeB, afterB));
console.log("Цикл:", hasCycle(beforeB, afterB));