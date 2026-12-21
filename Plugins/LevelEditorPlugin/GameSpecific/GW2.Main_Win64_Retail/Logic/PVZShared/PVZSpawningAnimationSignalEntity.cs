using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "PVZSpawningAnimationSignalEntityData")]
	public class PVZSpawningAnimationSignalEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PVZSpawningAnimationSignal";

		public PVZSpawningAnimationSignalEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

