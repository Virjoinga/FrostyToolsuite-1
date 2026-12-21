using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZFlyingNPCWaveActionData")]
	public class PVZFlyingNPCWaveAction : PVZCommanderActionBase
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZFlyingNPCWaveAction";

		public PVZFlyingNPCWaveAction(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

