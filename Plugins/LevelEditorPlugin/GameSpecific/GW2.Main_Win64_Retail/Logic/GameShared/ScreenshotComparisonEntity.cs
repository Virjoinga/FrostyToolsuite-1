using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "ScreenshotComparisonEntityData")]
	public class ScreenshotComparisonEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "ScreenshotComparison";

		public ScreenshotComparisonEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

