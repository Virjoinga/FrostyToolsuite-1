using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "DVRMomentsEntityData")]
	public class DVRMomentsEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "DVRMoments";

		public DVRMomentsEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

