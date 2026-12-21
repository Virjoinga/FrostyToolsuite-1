using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "SatelliteEMPActionData")]
	public class SatelliteEMPAction : CommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "SatelliteEMPAction";

		public SatelliteEMPAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

