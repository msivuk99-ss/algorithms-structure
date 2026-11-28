using System;
using System.Collections.Generic;

class Program
{
    static (Dictionary<string, int> dist, Dictionary<string, string> prev, int taken, int processed) Dijkstra(
        Dictionary<string, List<(string nb, int w)>> graph,
        string start)
    {
        var dist = new Dictionary<string, int>();
        var prev = new Dictionary<string, string>();
        var done = new HashSet<string>();
        int taken = 0;
        int processed = 0;

        foreach (var v in graph.Keys)
        {
            dist[v] = int.MaxValue;
        }
        dist[start] = 0;

        var queue = new PriorityQueue<string, int>();
        queue.Enqueue(start, 0);

        while (queue.TryDequeue(out string v, out int d))
        {
            taken++;

            if (done.Contains(v))
            {
                continue;
            }
            done.Add(v);

            processed++;
            foreach (var (nb, w) in graph[v])
            {
                int candidate = dist[v] + w;
                if (candidate < dist[nb])
                {
                    dist[nb] = candidate;
                    prev[nb] = v;
                    queue.Enqueue(nb, candidate);
                }
            }
        }

        return (dist, prev, taken, processed);
    }

    static List<string> BuildRoute(Dictionary<string, string> prev, string start, string target)
    {
        if (target != start && !prev.ContainsKey(target))
        {
            return new List<string>();
        }

        var route = new List<string>();
        string curr = target;

        while (curr != null)
        {
            route.Add(curr);
            if (curr == start)
            {
                break;
            }
            prev.TryGetValue(curr, out curr);
        }

        route.Reverse();
        return route;
    }

    static void Main()
    {
        var graph = new Dictionary<string, List<(string, int)>>
        {
            ["Склад"] = new() { ("Школа", 7), ("Ринок", 2), ("Лікарня", 12) },
            ["Школа"] = new() { ("Склад", 7), ("Ринок", 3), ("Бібліотека", 4) },
            ["Ринок"] = new() { ("Склад", 2), ("Школа", 3), ("Лікарня", 9) },
            ["Лікарня"] = new() { ("Склад", 12), ("Ринок", 9), ("Вокзал", 6), ("Парк", 5) },
            ["Бібліотека"] = new() { ("Школа", 4), ("Вокзал", 1) },
            ["Вокзал"] = new() { ("Бібліотека", 1), ("Лікарня", 6), ("Парк", 3) },
            ["Парк"] = new() { ("Вокзал", 3), ("Лікарня", 5) },
            ["Хутір"] = new()
        };

        Console.WriteLine("=== Завдання 1-4 ===");
        var (dist, prev, taken, processed) = Dijkstra(graph, "Склад");
        Console.WriteLine($"Вийнято з черги: {taken}; оброблено вершин: {processed}");

        foreach (var target in new[] { "Парк", "Лікарня", "Хутір" })
        {
            var route = BuildRoute(prev, "Склад", target);
            if (route.Count == 0)
            {
                Console.WriteLine($"{target}: маршруту немає");
            }
            else
            {
                Console.WriteLine($"{target}: {string.Join(" -> ", route)} ({dist[target]} хв)");
            }
        }

        var graphTask5 = new Dictionary<string, List<(string, int)>>
        {
            ["Склад"] = new() { ("Школа", 7), ("Ринок", 2), ("Лікарня", 12) },
            ["Школа"] = new() { ("Склад", 7), ("Ринок", 3), ("Бібліотека", 4) },
            ["Ринок"] = new() { ("Склад", 2), ("Школа", 3), ("Лікарня", 9) },
            ["Лікарня"] = new() { ("Склад", 12), ("Ринок", 9), ("Вокзал", 6), ("Парк", 5) },
            ["Бібліотека"] = new() { ("Школа", 4), ("Вокзал", 10) },
            ["Вокзал"] = new() { ("Бібліотека", 10), ("Лікарня", 6), ("Парк", 3) },
            ["Парк"] = new() { ("Вокзал", 3), ("Лікарня", 5) },
            ["Хутір"] = new()
        };

        Console.WriteLine("\n=== Завдання 5 ===");
        var (dist5, prev5, _, _) = Dijkstra(graphTask5, "Склад");
        var route5 = BuildRoute(prev5, "Склад", "Парк");
        Console.WriteLine($"Парк: {string.Join(" -> ", route5)} ({dist5["Парк"]} хв)");
    }
}