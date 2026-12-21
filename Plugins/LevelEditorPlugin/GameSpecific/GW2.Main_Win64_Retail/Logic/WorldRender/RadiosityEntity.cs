using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "RadiosityEntityData")]
	public class RadiosityEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Radiosity";

		public RadiosityEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

