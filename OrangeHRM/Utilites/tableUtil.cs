using System;
using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;

namespace Framework.Utilities
{
	public static class TableUtils
	{
		/// <summary>
		/// Finds a row in a div-based table by matching a value in a named column.
		/// Assumes the table uses ARIA roles: table/columnheader/row/cell.
		/// </summary>
		public static IWebElement FindRowByColumnValue(
			IWebElement tableElement,
			By headerBy,
			By rowBy,
			By cellBy,
			string columnName,
			string expectedValue)
		{
			if (tableElement == null) throw new ArgumentNullException(nameof(tableElement));

			// Build header map: header text -> column index (case-insensitive)
			var headerMap = BuildHeaderMap(tableElement, headerBy);

			var colKey = (columnName ?? "").Trim().ToLowerInvariant();
			if (!headerMap.TryGetValue(colKey, out var columnIndex))
			{
				var available = string.Join(", ", headerMap.Keys.OrderBy(k => k));
				throw new ArgumentException(
					$"Column '{columnName}' not found. Available columns: {available}"
				);
			}

			var rows = tableElement.FindElements(rowBy);

			foreach (var row in rows)
			{
				var cells = row.FindElements(cellBy);
				if (cells == null || cells.Count == 0) continue;

				if (columnIndex < cells.Count)
				{
					var cellText = (cells[columnIndex].Text ?? "").Trim();
					if (string.Equals(cellText, (expectedValue ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
						return row;
				}
			}

			return null;
		}

		/// <summary>
		/// Returns a dictionary mapping normalized header text to its index.
		/// Uses descendant text if header.Text is empty.
		/// </summary>
		private static Dictionary<string, int> BuildHeaderMap(IWebElement tableElement, By headerBy)
		{
			var headers = tableElement.FindElements(headerBy);

			var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

			for (int i = 0; i < headers.Count; i++)
			{
				var header = headers[i];

				// 1) Try direct text
				var text = (header.Text ?? "").Trim();

				// 2) Fall back to descendant text if direct text is empty
				if (string.IsNullOrWhiteSpace(text))
				{
					var descendants = header.FindElements(By.XPath(".//*[normalize-space()]"));
					text = string.Join(" ",
							descendants.Select(d => (d.Text ?? "").Trim())
									   .Where(t => t.Length > 0))
						.Trim();
				}

				if (string.IsNullOrWhiteSpace(text))
					continue;

				var norm = text.ToLowerInvariant();
				if (!map.ContainsKey(norm))
					map[norm] = i;
			}

			return map;
		}
	}
}
