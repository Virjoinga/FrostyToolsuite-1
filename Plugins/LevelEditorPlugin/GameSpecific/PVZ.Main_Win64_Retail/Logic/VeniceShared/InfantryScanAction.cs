using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "InfantryScanActionData")]
	public class InfantryScanAction : RadarScanAction
	{
		public new dynamic Data => data;
		public override string DisplayName => "InfantryScanAction";

		public InfantryScanAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

