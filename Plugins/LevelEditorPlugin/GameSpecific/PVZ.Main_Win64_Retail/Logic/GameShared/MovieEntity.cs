using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "MovieEntityData")]
	public class MovieEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "Movie";

		public MovieEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

